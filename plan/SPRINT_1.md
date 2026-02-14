# SPRINT 1 : Beat & Groove Core

> **Objectif** : Poser la fondation rythmique — un BeatTracker precis et un GrooveSystem fonctionnel
> **Prerequis** : Aucun (premier sprint)
> **Debloque** : Tous les sprints suivants

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | `BeatTracker.cs`, `GrooveSystem.cs` |
| **Fichiers modifies** | `GameEvents.cs`, `RhythmSystem.cs` |
| **Nouveaux events** | 8 events dans GameEvents |
| **Tests** | BeatTracker proximity calc, GrooveSystem tier transitions |

---

## TACHE 1.1 — GameEvents : Ajouter les events Beat & Groove

**Fichier** : `Scripts/Core/GameEvents.cs`

### Nouveaux events a ajouter

```csharp
// --- Beat & Rhythm ---
public static event Action OnBeat;                          // Fired every beat
public static event Action<float> OnBeatPhase;              // 0-1 position within current beat
public static event Action<string> OnDjembeTap;             // "perfect", "good", "miss"

// --- Groove ---
public static event Action<float> OnGrooveChanged;          // 0-100 groove level
public static event Action<int> OnGrooveTierChanged;        // 0-4 tier index
public static event Action OnFlowStateActivated;            // Entered tier 4 (100%)
public static event Action OnFlowStateEnded;                // Left tier 4
public static event Action<string, int> OnBeatAccuracy;     // member, bonus points (for on-beat member taps)
```

### Nouveaux Fire helpers

```csharp
public static void FireBeat() => OnBeat?.Invoke();
public static void FireBeatPhase(float phase) => OnBeatPhase?.Invoke(phase);
public static void FireDjembeTap(string accuracy) => OnDjembeTap?.Invoke(accuracy);
public static void FireGrooveChanged(float groove) => OnGrooveChanged?.Invoke(groove);
public static void FireGrooveTierChanged(int tier) => OnGrooveTierChanged?.Invoke(tier);
public static void FireFlowStateActivated() => OnFlowStateActivated?.Invoke();
public static void FireFlowStateEnded() => OnFlowStateEnded?.Invoke();
public static void FireBeatAccuracy(string member, int bonus) => OnBeatAccuracy?.Invoke(member, bonus);
```

### Reset statics

Ajouter les 8 events dans `ResetStatics()`.

---

## TACHE 1.2 — BeatTracker.cs (nouveau)

**Fichier** : `Scripts/Gameplay/BeatTracker.cs`
**Namespace** : `MariamJongle.Gameplay`
**Pattern** : `Singleton<BeatTracker>`

### Responsabilites

1. Tracker la position exacte dans le beat courant
2. Firer `OnBeat` a chaque beat
3. Firer `OnBeatPhase` chaque frame (0-1 position dans le beat)
4. Exposer `GetBeatProximity()` : distance en secondes au beat le plus proche
5. Exposer `GetBeatPhase()` : position 0-1 dans le beat courant
6. Supporter les changements de BPM (transitions)

### Interface publique

```csharp
public class BeatTracker : Singleton<BeatTracker>
{
    // Configuration
    [SerializeField] private float initialBPM = 90f;
    [SerializeField] private float perfectWindow = 0.100f;  // +-100ms
    [SerializeField] private float goodWindow = 0.200f;      // +-200ms

    // Public API
    public float CurrentBPM { get; }
    public float BeatInterval { get; }           // 60/BPM en secondes
    public int BeatCount { get; }                // nombre de beats depuis le debut
    public float BeatPhase { get; }              // 0-1 position dans le beat courant
    public float PerfectWindow => perfectWindow;
    public float GoodWindow => goodWindow;

    public void SetBPM(float bpm);
    public void ResetState();

    /// <summary>
    /// Distance en secondes au beat le plus proche (avant ou apres).
    /// 0 = exactement sur le beat, max = BeatInterval/2.
    /// </summary>
    public float GetBeatProximity();

    /// <summary>
    /// Evalue la precision d'un tap par rapport au beat.
    /// Retourne "perfect" (<=perfectWindow), "good" (<=goodWindow), ou "miss".
    /// </summary>
    public string EvaluateTapAccuracy();

    /// <summary>
    /// Quantize un temps arbitraire au beat le plus proche.
    /// Utile pour StarController (spawn sur le beat).
    /// </summary>
    public float QuantizeToNextBeat();
}
```

### Logique interne

```
Update():
  if state != Playing: return

  timeSinceLastBeat += Time.deltaTime

  // Fire beat phase chaque frame (pour visuels)
  beatPhase = timeSinceLastBeat / beatInterval
  GameEvents.FireBeatPhase(beatPhase)

  // Check si on a passe un beat
  if timeSinceLastBeat >= beatInterval:
    timeSinceLastBeat -= beatInterval  // garder le residu pour precision
    beatCount++
    GameEvents.FireBeat()

GetBeatProximity():
  float distForward = beatInterval - timeSinceLastBeat
  float distBackward = timeSinceLastBeat
  return Mathf.Min(distForward, distBackward)

EvaluateTapAccuracy():
  float proximity = GetBeatProximity()
  if proximity <= perfectWindow: return "perfect"
  if proximity <= goodWindow: return "good"
  return "miss"
```

### Sync audio (important)

Pour eviter le drift entre le timer interne et la musique :
```csharp
// Optionnel mais recommande : recaler le timer sur AudioSource.time
// quand un AudioSource de musique est disponible
public void SyncToAudioSource(AudioSource source)
{
    float audioTime = source.time;
    float beatsElapsed = audioTime / beatInterval;
    timeSinceLastBeat = (beatsElapsed % 1f) * beatInterval;
    beatCount = Mathf.FloorToInt(beatsElapsed);
}
```

### Integration avec RhythmSystem existant

Le RhythmSystem actuel fait deja du beat tracking basique. Deux options :
- **Option A (recommandee)** : RhythmSystem delegue a BeatTracker, garde le scoring on-beat
- **Option B** : RhythmSystem absorbe dans BeatTracker

Choix : **Option A** — moins de risque de regression.

---

## TACHE 1.3 — GrooveSystem.cs (nouveau)

**Fichier** : `Scripts/Gameplay/GrooveSystem.cs`
**Namespace** : `MariamJongle.Gameplay`
**Pattern** : `Singleton<GrooveSystem>`

### Responsabilites

1. Recevoir les taps djembe et calculer le groove gain/loss
2. Gerer la jauge groove (0-100) avec decay passif
3. Calculer et notifier les transitions de groove tier (0-4)
4. Exposer les multiplieurs de drain et score
5. Gerer le Flow State (tier 4 = 100%)

### Constantes de design

```csharp
// Groove gains/losses par tap
private const float PerfectBeatGain = 8f;    // +8% groove
private const float GoodBeatGain = 3f;       // +3% groove
private const float MissBeatLoss = 5f;       // -5% groove
private const float DecayPerBeat = 2f;       // -2% par beat manque
private const float OverheatBeatGain = 4f;   // +4% pendant member overheat

// Groove tier thresholds
private static readonly float[] TierThresholds = { 0f, 25f, 50f, 75f, 100f };
// Tier names: 0=Silence, 1=Cadence, 2=Rythme, 3=Transe, 4=Flow State

// Drain multipliers par tier
private static readonly float[] DrainMultipliers = { 1.0f, 0.85f, 0.75f, 0.65f, 0.50f };

// Score multipliers par tier
private static readonly float[] ScoreMultipliers = { 1.0f, 1.1f, 1.25f, 1.5f, 2.0f };

// Flow State
private const float FlowStateDuration = 5f;  // 5s de Flow State une fois atteint 100%
```

### Interface publique

```csharp
public class GrooveSystem : Singleton<GrooveSystem>
{
    // State
    public float GrooveLevel { get; }           // 0-100
    public int GrooveTier { get; }              // 0-4
    public bool IsFlowState { get; }
    public float FlowStateTimer { get; }        // temps restant en flow

    // Multipliers (lus par d'autres systemes)
    public float GetDrainMultiplier();           // 0.5 - 1.0
    public float GetScoreMultiplier();           // 1.0 - 2.0
    public float GetStarSpawnMultiplier();       // 1.0 - 1.3
    public float GetComboTimeoutMultiplier();    // 1.0 - 2.0

    // Actions
    public void HandleDjembeTap();               // Appele par InputManager
    public void ResetState();

    // Debug
    public string GetTierName();                 // "Silence", "Cadence", etc.
}
```

### Logique interne

```
OnEnable():
  GameEvents.OnBeat += HandleBeat
  GameEvents.OnDjembeTap += HandleDjembeTapAccuracy

OnDisable():
  unsub

HandleBeat():
  // Decay passif: si le joueur n'a pas tape le djembe ce beat, le groove baisse
  if !tappedThisBeat:
    ModifyGroove(-DecayPerBeat)
  tappedThisBeat = false

HandleDjembeTap():
  tappedThisBeat = true
  string accuracy = BeatTracker.Instance.EvaluateTapAccuracy()

  switch accuracy:
    "perfect": ModifyGroove(+PerfectBeatGain)
    "good":    ModifyGroove(+GoodBeatGain)
    "miss":    ModifyGroove(-MissBeatLoss)

  GameEvents.FireDjembeTap(accuracy)

ModifyGroove(float delta):
  float oldLevel = grooveLevel
  int oldTier = grooveTier

  grooveLevel = Clamp(grooveLevel + delta, 0, 100)
  grooveTier = CalculateTier(grooveLevel)

  GameEvents.FireGrooveChanged(grooveLevel)

  if grooveTier != oldTier:
    GameEvents.FireGrooveTierChanged(grooveTier)

    if grooveTier == 4 && oldTier < 4:
      EnterFlowState()
    if grooveTier < 4 && oldTier == 4:
      ExitFlowState()

Update():
  // Flow State countdown
  if isFlowState:
    flowTimer -= Time.deltaTime
    if flowTimer <= 0:
      ExitFlowState()

GetDrainMultiplier():
  return DrainMultipliers[grooveTier]

GetScoreMultiplier():
  return ScoreMultipliers[grooveTier]
```

### Interactions speciales

```csharp
// Pendant member overheat : le djembe donne un gain reduit mais accelere la recovery
// Le FatigueSystem ecoute OnDjembeTap et reduit son recoveryTimer de 0.5s si "perfect"

// En Griot mode : le groove ne decay pas (invincibilite inclut le groove)

// En Fever mode : les gains sont x1.5 (character "fired up")
```

---

## TACHE 1.4 — Refactor RhythmSystem.cs

**Fichier** : `Scripts/Gameplay/RhythmSystem.cs`

### Changements

Le RhythmSystem existant garde son role de scoring on-beat pour les taps membres,
mais delegue le beat tracking a BeatTracker :

```csharp
// AVANT
private void Update()
{
    timeSinceLastBeat += Time.deltaTime;
    if (timeSinceLastBeat >= beatInterval) { ... }
}

// APRES
// RhythmSystem n'a plus de Update() pour le beat tracking.
// Il ecoute GameEvents.OnButtonPressed et utilise BeatTracker.Instance.EvaluateTapAccuracy()

private void HandleButtonPressed(string member)
{
    if (member == "bonus" || member == "djembe") return;
    if (BeatTracker.Instance == null) return;

    string accuracy = BeatTracker.Instance.EvaluateTapAccuracy();

    if (accuracy == "perfect")
    {
        ScoreSystem.Instance?.AddScore(rhythmBonusPoints, "RYTHME!");
        GameEvents.FireBeatAccuracy(member, rhythmBonusPoints);
    }
    else if (accuracy == "good")
    {
        int halfBonus = rhythmBonusPoints / 2;
        ScoreSystem.Instance?.AddScore(halfBonus, "rythme");
        GameEvents.FireBeatAccuracy(member, halfBonus);
    }
}
```

Supprimer :
- `timeSinceLastBeat` (remplace par BeatTracker)
- `beatInterval` (remplace par BeatTracker.BeatInterval)
- `beatCount` (remplace par BeatTracker.BeatCount)
- Le `Update()` entier

Garder :
- `HandleBPMChanged()` → appelle `BeatTracker.Instance.SetBPM()`
- `HandleButtonPressed()` → refactored comme ci-dessus
- `ResetState()` → appelle `BeatTracker.Instance.ResetState()`

---

## TACHE 1.5 — Tests

**Fichier** : `Scripts/Tests/Editor/BeatTrackerTests.cs`

```csharp
// Tests EditMode :
// - GetBeatProximity retourne 0 exactement sur le beat
// - GetBeatProximity retourne beatInterval/2 au milieu du beat
// - EvaluateTapAccuracy retourne "perfect" dans la fenetre
// - EvaluateTapAccuracy retourne "good" dans la fenetre elargie
// - EvaluateTapAccuracy retourne "miss" hors fenetre
// - SetBPM change beatInterval correctement
```

**Fichier** : `Scripts/Tests/Editor/GrooveSystemTests.cs`

```csharp
// Tests EditMode :
// - Perfect beat augmente groove de 8
// - Miss diminue groove de 5
// - Groove clamp entre 0 et 100
// - Tier transitions correctes (24→25 = tier 0→1)
// - GetDrainMultiplier retourne la valeur correcte par tier
// - GetScoreMultiplier retourne la valeur correcte par tier
// - Flow State s'active a 100%
```

---

## CRITERES DE COMPLETION

- [ ] `BeatTracker.cs` compile et expose GetBeatProximity/EvaluateTapAccuracy
- [ ] `GrooveSystem.cs` compile et expose GetDrainMultiplier/GetScoreMultiplier
- [ ] GameEvents a les 8 nouveaux events + fire helpers + reset statics
- [ ] RhythmSystem refactored pour utiliser BeatTracker
- [ ] Tests EditMode passent
- [ ] Aucune regression sur les tests existants (ScoreSystem, ComboSystem, etc.)

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes estimees |
|--------|---------|----------------|
| CREATE | `Scripts/Gameplay/BeatTracker.cs` | ~130 |
| CREATE | `Scripts/Gameplay/GrooveSystem.cs` | ~200 |
| MODIFY | `Scripts/Core/GameEvents.cs` | +40 lignes |
| MODIFY | `Scripts/Gameplay/RhythmSystem.cs` | Refactor ~60 lignes |
| CREATE | `Scripts/Tests/Editor/BeatTrackerTests.cs` | ~80 |
| CREATE | `Scripts/Tests/Editor/GrooveSystemTests.cs` | ~100 |
