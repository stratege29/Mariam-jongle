# SPRINT 5 : Depth & Skill Ceiling

> **Objectif** : Ajouter des techniques avancees qui recompensent les joueurs experts — le skill ceiling explose
> **Prerequis** : Sprint 1 (BeatTracker, GrooveSystem) + Sprint 3 (beat scoring)
> **Debloque** : Sprint 6 (progression data pour les patterns/objectifs)

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | `RhythmPatternData.cs`, `ChainComboTracker.cs` |
| **Fichiers modifies** | `ScoreSystem.cs`, `ComboSystem.cs`, `BeatTracker.cs` |
| **Impact** | 3 nouvelles techniques avancees : Rhythm Patterns, Clutch Groove, Chain Combo |
| **Resultat** | Un joueur expert score 5-10x plus qu'un casual grace aux techniques rythmiques |

---

## TACHE 5.1 — RhythmPatternData.cs (nouveau)

**Fichier** : `Scripts/Data/RhythmPatternData.cs`
**Namespace** : `MariamJongle.Data`

### Concept

Chaque niveau peut avoir un **pattern rythmique** que le joueur doit reproduire au djembe.
Au lieu de taper "n'importe quand sur le beat", le joueur doit taper le BON beat.

```
Pattern "Noire" (basique):     [TAP] [TAP] [TAP] [TAP]  (chaque beat)
Pattern "Blanche":             [TAP] [---] [TAP] [---]  (un beat sur deux)
Pattern "Syncope":             [---] [TAP] [---] [TAP]  (off-beat emphasis)
Pattern "Coupe-Decale":        [TAP] [---] [TAP] [TAP]  (signature CD)
Pattern "Zouglou":             [TAP] [TAP] [---] [TAP]  (3/4 feel)
Pattern "Double":              [TAP] [TAP] [---] [---]  (burst)
Pattern "Triple":              [TAP] [TAP] [TAP] [---]  (3+1)
Pattern "Silence":             [---] [---] [---] [---]  (pas de djembe ce cycle)
```

### ScriptableObject

```csharp
[CreateAssetMenu(fileName = "RhythmPattern", menuName = "MariamJongle/Rhythm Pattern")]
public class RhythmPatternData : ScriptableObject
{
    [Header("Identification")]
    public string patternName;       // "Coupe-Decale"
    public string displayName;       // "Coupe-Decale" (localized)

    [Header("Pattern")]
    [Tooltip("true = tap required on this beat, false = rest")]
    public bool[] beats;             // ex: [true, false, true, true]

    [Header("Difficulty")]
    [Range(0f, 1f)]
    public float difficultyRating;   // 0 = facile, 1 = extreme

    [Header("Visual")]
    [Tooltip("Color hint for the beat indicator")]
    public Color patternColor = Color.white;

    /// <summary>
    /// Returns whether a tap is expected at the given beat index (modulo pattern length).
    /// </summary>
    public bool IsTapBeat(int beatIndex)
    {
        if (beats == null || beats.Length == 0) return true; // default: tap every beat
        return beats[beatIndex % beats.Length];
    }

    /// <summary>
    /// Pattern length in beats.
    /// </summary>
    public int Length => beats != null ? beats.Length : 1;
}
```

### Patterns a creer (ScriptableObject assets)

| Nom | Beats | Difficulte | Monde |
|-----|-------|-----------|-------|
| Noire | `[T]` | 0.1 | 1 (tutoriel) |
| Blanche | `[T, -]` | 0.2 | 1 (niveaux 1-3) |
| Syncope | `[-, T, -, T]` | 0.4 | 1 (niveaux 4-8) |
| Coupe-Decale | `[T, -, T, T]` | 0.5 | 1 (niveaux 9-12) |
| Zouglou | `[T, T, -, T]` | 0.5 | 1 (niveaux 13-15) |
| Double | `[T, T, -, -]` | 0.3 | 2 |
| Triple | `[T, T, T, -]` | 0.6 | 2 |
| Afrobeat | `[T, -, T, -, T, T, -, T]` | 0.7 | 3 |
| Djembe Solo | `[T, T, T, T, -, T, T, -]` | 0.8 | 4 |
| Chaos | `[T, -, T, T, T, -, -, T]` | 0.9 | 5+ |

---

## TACHE 5.2 — BeatTracker : Pattern Integration

**Fichier** : `Scripts/Gameplay/BeatTracker.cs`

### Ajouts

```csharp
// AJOUTER champ
private RhythmPatternData currentPattern;

// AJOUTER methodes publiques
/// <summary>
/// Sets the rhythm pattern for the current level.
/// Called by LevelManager when loading a level.
/// </summary>
public void SetPattern(RhythmPatternData pattern)
{
    currentPattern = pattern;
}

/// <summary>
/// Returns true if the current beat expects a djembe tap.
/// If no pattern is set, every beat is a tap beat (classic behavior).
/// </summary>
public bool IsCurrentBeatTapBeat()
{
    if (currentPattern == null) return true;
    return currentPattern.IsTapBeat(BeatCount);
}

/// <summary>
/// Returns the full pattern for UI display.
/// </summary>
public RhythmPatternData CurrentPattern => currentPattern;
```

### Modification dans Update (fire event different pour tap beats vs rest beats)

```csharp
// Dans le block qui fire OnBeat:
if (timeSinceLastBeat >= beatInterval)
{
    timeSinceLastBeat -= beatInterval;
    beatCount++;
    GameEvents.FireBeat();

    // NOUVEAU : signaler si c'est un tap-beat ou un rest-beat
    // (pour que le UI affiche le pattern correctement)
}
```

---

## TACHE 5.3 — GrooveSystem : Pattern-Aware Scoring

**Fichier** : `Scripts/Gameplay/GrooveSystem.cs`

### Modifications dans HandleDjembeTap

```csharp
public void HandleDjembeTap()
{
    if (BeatTracker.Instance == null) return;

    tappedThisBeat = true;
    string accuracy = BeatTracker.Instance.EvaluateTapAccuracy();
    bool isTapBeat = BeatTracker.Instance.IsCurrentBeatTapBeat();

    if (isTapBeat)
    {
        // Beat ou on DOIT taper
        switch (accuracy)
        {
            case "perfect":
                ModifyGroove(PerfectBeatGain);
                break;
            case "good":
                ModifyGroove(GoodBeatGain);
                break;
            case "miss":
                ModifyGroove(-MissBeatLoss);
                break;
        }
    }
    else
    {
        // Beat ou on ne devait PAS taper (rest beat)
        // Taper sur un rest beat = petite penalite
        ModifyGroove(-RestBeatPenalty);  // -3%
        accuracy = "rest_miss";
    }

    GameEvents.FireDjembeTap(accuracy);
}
```

### Decay modifie pour les rest beats

```csharp
// NOUVEAU const
private const float RestBeatPenalty = 3f;

// Dans HandleBeat:
private void HandleBeat()
{
    bool isTapBeat = BeatTracker.Instance?.IsCurrentBeatTapBeat() ?? true;

    if (isTapBeat && !tappedThisBeat)
    {
        // Missed a tap beat = decay (EXISTANT)
        ModifyGroove(-DecayPerBeat);
    }
    // Rest beats: pas de decay si le joueur n'a pas tape
    // (ne pas punir le joueur pour avoir correctement "reste")

    tappedThisBeat = false;
}
```

---

## TACHE 5.4 — Clutch Groove (technique avancee #1)

### Concept

Taper un bouton membre quand la barre est < 10% (clutch) ET on-beat = **CLUTCH GROOVE**.
Recompense doublement le joueur qui maitrise BOTH le timing des barres et le rythme.

### Implementation dans ScoreSystem.cs

**Fichier** : `Scripts/Gameplay/ScoreSystem.cs`

```csharp
// AJOUTER constante
private const int clutchGroovePoints = 200;
private const float clutchGrooveGain = 12f;

// MODIFIER HandleMemberBarHit, dans le block clutch:
if (barValue <= clutchThreshold)
{
    // Verifier si c'est on-beat
    bool isOnBeat = false;
    if (BeatTracker.Instance != null)
    {
        string acc = BeatTracker.Instance.EvaluateTapAccuracy();
        isOnBeat = (acc == "perfect");
    }

    if (isOnBeat)
    {
        // CLUTCH GROOVE : la combinaison ultime
        points = clutchGroovePoints;  // 200 au lieu de 100
        timing = "CLUTCH GROOVE!";

        // Bonus groove instantane
        if (GrooveSystem.Instance != null)
            GrooveSystem.Instance.AddDirectGroove(clutchGrooveGain);

        // Event special pour VFX/audio
        GameEvents.FireBeatAccuracy(member, clutchGroovePoints);
    }
    else
    {
        points = clutchPoints;  // 100 normal
        timing = "CLUTCH!";
    }
}
```

### Ajout dans GrooveSystem

```csharp
/// <summary>
/// Direct groove modification from external sources (Clutch Groove, Chain Combo).
/// Bypasses the djembe tap logic.
/// </summary>
public void AddDirectGroove(float amount)
{
    ModifyGroove(amount);
}
```

---

## TACHE 5.5 — ChainComboTracker.cs (nouveau) — Technique avancee #2

**Fichier** : `Scripts/Gameplay/ChainComboTracker.cs`
**Namespace** : `MariamJongle.Gameplay`

### Concept

Le joueur tape pied → tete → epaule (dans l'ordre) et chaque tap est on-beat :
= **CHAIN COMBO x3** = 500 points bonus + groove +15%.

Si le joueur enchaine une deuxieme sequence immediatement :
= **CHAIN COMBO x6** = 800 points, etc.

### Implementation

```csharp
public class ChainComboTracker : Singleton<ChainComboTracker>
{
    [Header("Chain Settings")]
    [SerializeField] private int chainBonusBase = 500;
    [SerializeField] private float chainGrooveBonus = 15f;
    [SerializeField] private float chainTimeout = 2f;          // secondes pour completer la sequence

    // La sequence attendue
    private static readonly string[] ChainSequence = { "pied", "tete", "epaule" };

    // State
    private int chainProgress;        // 0, 1, 2 (index dans la sequence)
    private int chainMultiplier;      // 1, 2, 3... (combien de chains consecutives)
    private float lastChainTapTime;
    private bool[] tapsOnBeat;        // track si chaque tap de la chain est on-beat

    private void OnEnable()
    {
        GameEvents.OnButtonPressed += HandleButtonPressed;
    }

    private void OnDisable()
    {
        GameEvents.OnButtonPressed -= HandleButtonPressed;
    }

    private void Update()
    {
        // Timeout: si trop longtemps entre les taps, reset la chain
        if (chainProgress > 0 && Time.time - lastChainTapTime > chainTimeout)
        {
            ResetChain();
        }
    }

    private void HandleButtonPressed(string member)
    {
        if (member == "bonus" || member == "djembe") return;

        string expectedMember = ChainSequence[chainProgress];

        if (member == expectedMember)
        {
            // Bon membre dans la sequence
            lastChainTapTime = Time.time;

            // Verifier si on-beat
            bool isOnBeat = false;
            if (BeatTracker.Instance != null)
            {
                string acc = BeatTracker.Instance.EvaluateTapAccuracy();
                isOnBeat = (acc == "perfect" || acc == "good");
            }
            tapsOnBeat[chainProgress] = isOnBeat;

            chainProgress++;

            if (chainProgress >= ChainSequence.Length)
            {
                // Sequence complete !
                CompleteChain();
            }
        }
        else
        {
            // Mauvais membre: reset la chain, recommencer avec ce tap si c'est "pied"
            ResetChain();
            if (member == ChainSequence[0])
            {
                chainProgress = 1;
                lastChainTapTime = Time.time;
                tapsOnBeat[0] = BeatTracker.Instance?.EvaluateTapAccuracy() != "miss";
            }
        }
    }

    private void CompleteChain()
    {
        chainMultiplier++;

        // Compter combien de taps etaient on-beat
        int onBeatCount = 0;
        foreach (bool b in tapsOnBeat)
            if (b) onBeatCount++;

        // Points: base * multiplier, bonus si tous on-beat
        int points = chainBonusBase * chainMultiplier;
        if (onBeatCount == 3)
        {
            points = Mathf.RoundToInt(points * 1.5f);  // +50% si tous on-beat
        }

        // Donner les points
        if (ScoreSystem.Instance != null)
        {
            string label = onBeatCount == 3
                ? $"CHAIN PARFAITE x{chainMultiplier * 3}!"
                : $"CHAIN x{chainMultiplier * 3}!";
            ScoreSystem.Instance.AddScore(points, label);
        }

        // Groove bonus
        if (GrooveSystem.Instance != null)
        {
            float grooveGain = chainGrooveBonus * (onBeatCount == 3 ? 1.5f : 1f);
            GrooveSystem.Instance.AddDirectGroove(grooveGain);
        }

        // Fire event pour VFX
        GameEvents.FireChainCombo(chainMultiplier * 3, onBeatCount == 3);

        // Reset progress mais garder le multiplier (pour chains consecutives)
        chainProgress = 0;
        tapsOnBeat = new bool[3];
    }

    private void ResetChain()
    {
        chainProgress = 0;
        chainMultiplier = 0;
        tapsOnBeat = new bool[3];
    }

    public void ResetState()
    {
        ResetChain();
    }
}
```

### Nouvel event dans GameEvents.cs

```csharp
// AJOUTER
public static event Action<int, bool> OnChainCombo;   // chainCount, isPerfect
public static void FireChainCombo(int count, bool perfect) => OnChainCombo?.Invoke(count, perfect);
// + reset dans ResetStatics
```

---

## TACHE 5.6 — Boss Rhythm Battles (design spec)

### Concept

Les boss levels (1-16, 2-16, etc.) deviennent des duels rythmiques.
Le boss "joue" un pattern → le joueur doit le reproduire au djembe.

### Mechanique

```
Phase 1 (20s): Boss joue pattern simple [T, -, T, T]
  → Joueur reproduit
  → Si groove > 75% pendant 10s: boss perd 25% de vie

Phase 2 (20s): Boss accelere le BPM (90 → 110)
  → Pattern reste le meme mais plus rapide
  → Si groove > 75% pendant 10s: boss perd 25% de vie

Phase 3 (20s): Boss change de pattern [T, T, -, T, -, T, T, -]
  → Plus complexe, le joueur doit s'adapter
  → Si groove > 75% pendant 10s: boss perd 25% de vie

Phase 4 (30s): Chaos — BPM 130, pattern aleatoire toutes les 8 beats
  → Si groove > 50% pendant 15s: boss vaincu
```

### Integration avec BossPhaseData existant

Le `BossPhaseData` existant supporte deja les phases.
Ajouter un champ `RhythmPatternData` par phase :

```csharp
// Dans BossPhaseData (ou nouvelle structure):
[System.Serializable]
public class BossRhythmPhase
{
    public RhythmPatternData rhythmPattern;  // Pattern a reproduire
    public float targetBPM;                   // BPM de cette phase
    public float phaseDuration;               // Duree en secondes
    public float grooveThreshold = 75f;       // Groove minimum pour "endommager" le boss
    public float damageHoldTime = 10f;        // Temps a maintenir le groove au-dessus du seuil
}
```

**Note** : L'implementation complete des boss rhythm battles sera finalisee dans le Sprint 6
quand les LevelData seront mis a jour. Le Sprint 5 pose juste les bases (RhythmPatternData).

---

## TABLEAU DE SKILL CEILING

| Technique | Difficulte | Score bonus | Groove bonus | Quand le joueur la decouvre |
|-----------|-----------|-------------|-------------|---------------------------|
| Tap basique | Trivial | 10pts | 0 | Immediatement |
| Tap on-beat (membre) | Facile | +50% | 0 | Apres 2-3 parties |
| Djembe on-beat | Moyen | indirect (groove → score mult) | +8% | Tutoriel djembe |
| Clutch (barre <10%) | Dur | 100pts | 0 | Apres 10+ parties |
| **Clutch Groove** (clutch + on-beat) | Tres dur | **200pts** | **+12%** | Joueur avance |
| **Chain Combo** (pied→tete→epaule) | Dur | **500pts+** | **+15%** | Joueur expert |
| **Chain Parfaite** (chain + tous on-beat) | Extreme | **750pts+** | **+22.5%** | Top players |
| **Pattern mastery** (boss rhythms) | Variable | Requis pour boss | Requis pour boss | Boss levels |

---

## CRITERES DE COMPLETION

- [ ] RhythmPatternData SO cree avec au moins 5 patterns differents
- [ ] BeatTracker expose IsCurrentBeatTapBeat() et CurrentPattern
- [ ] GrooveSystem penalise les taps sur rest-beats (-3%)
- [ ] GrooveSystem ne penalise PAS le decay sur les rest-beats (silence correct)
- [ ] Clutch Groove donne 200pts + groove +12% quand barre <10% ET on-beat
- [ ] ChainComboTracker detecte pied→tete→epaule et donne le bonus
- [ ] Chain Parfaite (tous on-beat) donne +50% points supplementaires
- [ ] Event OnChainCombo est fire pour le VFX
- [ ] Le chainMultiplier s'accumule sur les chains consecutives

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes estimees |
|--------|---------|----------------|
| CREATE | `Scripts/Data/RhythmPatternData.cs` | ~60 |
| CREATE | `Scripts/Gameplay/ChainComboTracker.cs` | ~140 |
| MODIFY | `Scripts/Gameplay/BeatTracker.cs` | +30 lignes (pattern API) |
| MODIFY | `Scripts/Gameplay/GrooveSystem.cs` | +30 lignes (pattern-aware, AddDirectGroove) |
| MODIFY | `Scripts/Gameplay/ScoreSystem.cs` | +20 lignes (clutch groove) |
| MODIFY | `Scripts/Core/GameEvents.cs` | +5 lignes (OnChainCombo) |
