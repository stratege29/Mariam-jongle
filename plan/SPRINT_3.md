# SPRINT 3 : Gameplay Integration

> **Objectif** : Le groove et le beat affectent TOUS les systemes existants — le rythme devient structurel
> **Prerequis** : Sprint 1 (BeatTracker, GrooveSystem)
> **Parallelisable avec** : Sprint 4 (Juice)
> **Debloque** : Sprint 5 (Depth)

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | Aucun |
| **Fichiers modifies** | `BarController.cs`, `ScoreSystem.cs`, `StarController.cs`, `ComboSystem.cs`, `DifficultyManager.cs` |
| **Impact** | Le groove modifie le drain, le score, le spawn d'etoiles, le combo timeout |
| **Resultat** | Jouer le djembe on-beat a un impact reel et tangible sur toute la partie |

---

## TACHE 3.1 — BarController : Drain Pulse au Beat

**Fichier** : `Scripts/Gameplay/BarController.cs`

### Concept : Beat-Synced Drain

Au lieu d'un drain lineaire continu, les barres drainent par **pulses au beat**.
Visuellement, les segments "sautent" rythmiquement au lieu de fondre smooth.

```
AVANT (drain lineaire):
  frame 1: 87.3%  frame 2: 87.2%  frame 3: 87.1%  (invisible au joueur)

APRES (drain pulse):
  beat 1: 90%  (pas de drain entre les beats)
  beat 2: 87%  (-3% d'un coup)
  beat 3: 84%  (-3% d'un coup)
  Le joueur VOIT le rythme dans les barres
```

### Changements dans Update()

```csharp
// AJOUTER un accumulateur de drain
private float accumulatedDrain = 0f;

// MODIFIER Update()
private void Update()
{
    if (!isActive) return;
    if (GameManager.Instance == null) return;
    if (GameManager.Instance.CurrentState != GameState.Playing) return;

    if (graceTimer > 0f) { graceTimer -= Time.deltaTime; return; }

    if (memberName != "bonus")
    {
        if (DifficultyManager.Instance == null) return;

        // Accumuler le drain (pas l'appliquer immediatement)
        float baseDrain = DifficultyManager.Instance.GetMemberDrainRate(memberName) * Time.deltaTime;

        // NOUVEAU : Appliquer le multiplicateur groove
        float grooveMultiplier = 1f;
        if (GrooveSystem.Instance != null)
            grooveMultiplier = GrooveSystem.Instance.GetDrainMultiplier();

        accumulatedDrain += baseDrain * grooveMultiplier;

        // NE PAS appliquer le drain ici — attendre le beat
        // (le drain est applique dans ApplyBeatDrain, appele par OnBeat)
    }
    else if (hasStar)
    {
        float drainAmount = drainRate * GameManager.Instance.CurrentSpeedMultiplier * Time.deltaTime;
        SetValue(currentValue - drainAmount);
    }

    // Smooth visual (inchange)
    displayedValue = Mathf.Lerp(displayedValue, currentValue, Time.deltaTime * SmoothSpeed);
    if (Mathf.Abs(displayedValue - currentValue) < 0.1f)
        displayedValue = currentValue;
    UpdateSegmentVisuals();
}
```

### Nouvelle methode : ApplyBeatDrain

```csharp
// AJOUTER
private void OnEnable()
{
    GameEvents.OnButtonPressed += HandleButtonPressed;
    GameEvents.OnBeat += ApplyBeatDrain;           // NOUVEAU
}

private void OnDisable()
{
    GameEvents.OnButtonPressed -= HandleButtonPressed;
    GameEvents.OnBeat -= ApplyBeatDrain;            // NOUVEAU
}

/// <summary>
/// Applique le drain accumule d'un coup au moment du beat.
/// Les barres "sautent" visuellement sur le beat, pas smooth.
/// </summary>
private void ApplyBeatDrain()
{
    if (!isActive || memberName == "bonus") return;
    if (accumulatedDrain <= 0f) return;

    SetValue(currentValue - accumulatedDrain);
    accumulatedDrain = 0f;

    // Check game over
    if (currentValue <= 0f && !isDepleted)
    {
        isDepleted = true;
        GameEvents.FireBarDepleted(memberName);
        GameManager.Instance.TriggerGameOver();
    }
}
```

### Groove regen passive (Tier 3+)

```csharp
// AJOUTER dans ApplyBeatDrain, avant le drain
if (GrooveSystem.Instance != null && GrooveSystem.Instance.GrooveTier >= 3)
{
    // Passive regen: +1% par beat a tier 3 (Transe)
    float regen = 1f;
    if (GrooveSystem.Instance.IsFlowState) regen = 2f;  // +2% en Flow State
    SetValue(currentValue + regen);
}
```

### ResetState update

```csharp
// AJOUTER dans ResetState()
accumulatedDrain = 0f;
```

---

## TACHE 3.2 — ScoreSystem : Beat Accuracy Bonus + Groove Multiplier

**Fichier** : `Scripts/Gameplay/ScoreSystem.cs`

### Changements dans HandleMemberBarHit

```csharp
private void HandleMemberBarHit(string member, float barValue)
{
    // (calcul timing bonus existant : clutch/parfait/bon — INCHANGE)
    int points = /* ... existant ... */;

    // Combo multiplier (INCHANGE)
    int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 0;
    float comboMultiplier = 1f + (combo * 0.1f);
    points = Mathf.RoundToInt(points * comboMultiplier);

    // Fever mode (INCHANGE)
    if (GameManager.Instance != null && GameManager.Instance.IsFeverMode)
        points *= 2;

    // NOUVEAU : Groove score multiplier
    if (GrooveSystem.Instance != null)
    {
        float grooveMult = GrooveSystem.Instance.GetScoreMultiplier();
        points = Mathf.RoundToInt(points * grooveMult);
    }

    // NOUVEAU : Beat accuracy bonus (tap on-beat = bonus supplementaire)
    if (BeatTracker.Instance != null)
    {
        string accuracy = BeatTracker.Instance.EvaluateTapAccuracy();
        if (accuracy == "perfect")
        {
            int beatBonus = Mathf.RoundToInt(points * 0.5f);  // +50%
            points += beatBonus;
            // Pas de popup separe — le popup principal est deja affiche
            // Le RhythmSystem gere son propre popup "RYTHME!"
        }
        else if (accuracy == "good")
        {
            int beatBonus = Mathf.RoundToInt(points * 0.2f);  // +20%
            points += beatBonus;
        }
    }

    AddScore(points, timing);
}
```

### HandleStarCollected update

```csharp
private void HandleStarCollected(string member)
{
    int combo = ComboSystem.Instance != null ? ComboSystem.Instance.CurrentCombo : 1;
    int bonus = starBaseBonus * Mathf.Max(combo, 1);

    // NOUVEAU : Groove multiplier sur star bonus aussi
    if (GrooveSystem.Instance != null)
        bonus = Mathf.RoundToInt(bonus * GrooveSystem.Instance.GetScoreMultiplier());

    AddScore(bonus, $"x{combo}!");
}
```

---

## TACHE 3.3 — StarController : Beat-Quantized Spawn

**Fichier** : `Scripts/Gameplay/StarController.cs`

### Concept

Les etoiles n'apparaissent plus a des moments aleatoires — elles spawn SUR le beat.
Le joueur peut anticiper : "une etoile arrive au prochain beat".

### Changements dans SpawnLoop

```csharp
private IEnumerator SpawnLoop()
{
    yield return new WaitForSeconds(initialDelay);

    while (true)
    {
        // NOUVEAU : Attendre le prochain beat avant de spawner
        yield return WaitForNextBeat();

        SpawnStar();

        // Calculer l'intervalle (EXISTANT mais modifie)
        float speedMult = GameManager.Instance != null
            ? GameManager.Instance.CurrentSpeedMultiplier : 1f;

        float interval = baseSpawnInterval / speedMult;
        interval = Mathf.Max(interval, minSpawnInterval);

        // NOUVEAU : Groove accelere les spawns
        if (GrooveSystem.Instance != null)
        {
            float grooveMult = GrooveSystem.Instance.GetStarSpawnMultiplier();
            interval /= grooveMult;  // Plus de groove = interval plus court = plus d'etoiles
        }

        // Randomness (EXISTANT)
        interval += Random.Range(-0.5f, 1f);
        interval = Mathf.Max(interval, 0.5f);

        yield return new WaitForSeconds(interval);
    }
}

/// <summary>
/// Attend le prochain evenement OnBeat avant de continuer.
/// Garantit que le star spawn est aligne au beat.
/// </summary>
private IEnumerator WaitForNextBeat()
{
    bool beatReceived = false;

    void OnBeat() { beatReceived = true; }
    GameEvents.OnBeat += OnBeat;

    while (!beatReceived)
        yield return null;

    GameEvents.OnBeat -= OnBeat;
}
```

### RemoveStarAfterDelay : quantize la disparition aussi

```csharp
private IEnumerator RemoveStarAfterDelay(BarController bar)
{
    float speedMult = GameManager.Instance != null
        ? GameManager.Instance.CurrentSpeedMultiplier : 1f;
    float duration = starDuration / speedMult;
    duration = Mathf.Max(duration, 1f);

    yield return new WaitForSeconds(duration);

    // NOUVEAU : Attendre le prochain beat pour retirer l'etoile
    yield return WaitForNextBeat();

    if (bar.HasStar)
    {
        bar.RemoveStar();
        GameEvents.FireStarMissed(bar.MemberName);
    }
}
```

### Flow State : Auto-collect stars

```csharp
// AJOUTER dans OnEnable/OnDisable
GameEvents.OnFlowStateActivated += HandleFlowState;
GameEvents.OnFlowStateEnded += HandleFlowStateEnd;

private bool isFlowStateActive = false;

private void HandleFlowState()
{
    isFlowStateActive = true;
    // Auto-collect toutes les etoiles actives
    AutoCollectAllStars();
}

private void HandleFlowStateEnd()
{
    isFlowStateActive = false;
}

private void AutoCollectAllStars()
{
    if (bars == null) return;
    foreach (var bar in bars)
    {
        if (bar.HasStar)
        {
            bar.RemoveStar();
            GameEvents.FireStarCollected(bar.MemberName);
        }
    }
}

// MODIFIER SpawnStar() : si en Flow State, auto-collect immediatement
private void SpawnStar()
{
    // ... code existant ...
    selectedBar.ShowStar();

    if (isFlowStateActive)
    {
        // Auto-collect apres un mini delai (pour que le joueur voie l'etoile)
        StartCoroutine(AutoCollectAfterDelay(selectedBar, 0.3f));
    }
    else
    {
        var removalCoroutine = StartCoroutine(RemoveStarAfterDelay(selectedBar));
        removalCoroutines.Add(removalCoroutine);
    }
}

private IEnumerator AutoCollectAfterDelay(BarController bar, float delay)
{
    yield return new WaitForSeconds(delay);
    if (bar.HasStar)
    {
        bar.RemoveStar();
        GameEvents.FireStarCollected(bar.MemberName);
    }
}
```

---

## TACHE 3.4 — ComboSystem : Groove-Extended Timeout

**Fichier** : `Scripts/Gameplay/ComboSystem.cs`

### Changement dans Update

```csharp
private void Update()
{
    if (currentCombo > 0)
    {
        // MODIFIE : timeout modifie par groove
        float effectiveTimeout = comboTimeout;
        if (GrooveSystem.Instance != null)
            effectiveTimeout *= GrooveSystem.Instance.GetComboTimeoutMultiplier();

        if (Time.time - lastStarTime > effectiveTimeout)
        {
            LoseCombo();
        }
    }
}
```

Pas d'autre changement dans ComboSystem.

---

## TACHE 3.5 — DifficultyManager : Groove Integration

**Fichier** : `Scripts/Core/DifficultyManager.cs`

### Changement dans GetMemberDrainRate

Le groove multiplier est deja applique dans BarController (tache 3.1),
donc DifficultyManager n'a PAS besoin de changer.

Cependant, ajouter un accesseur pour que d'autres systemes puissent
connaitre le drain rate "avant groove" :

```csharp
/// <summary>
/// Returns the raw drain rate for a member (before groove modifier).
/// Used by UI to show "base" drain speed.
/// </summary>
public float GetRawMemberDrainRate(string member)
{
    if (gameData == null) return 12f;
    float baseRate = member switch
    {
        "pied"   => gameData.piedDrainRate,
        "tete"   => gameData.teteDrainRate,
        "epaule" => gameData.epauleDrainRate,
        _        => 12f
    };
    return baseRate * currentSpeedMultiplier;
}
```

---

## TABLEAU D'IMPACT

| Systeme | Avant | Apres | Changement |
|---------|-------|-------|------------|
| **Bar drain** | Lineaire continu | Pulse au beat, modifie par groove tier | Visuellement rythmique, groove = survie |
| **Score** | Base + combo + fever | Base + combo + fever + groove mult + beat accuracy | Le rythme multiplie tout |
| **Stars** | Spawn random | Spawn sur le beat, auto-collect en Flow State | Anticipation rythmique |
| **Combo timeout** | 5s fixe | 5-10s selon groove tier | Groove protege le combo |
| **Difficulte** | Speed mult seul | Speed mult + groove modifier | Groove = outil de gestion de difficulte |

---

## CRITERES DE COMPLETION

- [ ] Les barres drainent par pulse au beat (pas smooth constant)
- [ ] Groove tier 2+ : les barres drainent visiblement plus lentement
- [ ] Score affiche est plus haut quand groove est haut
- [ ] Taper un membre on-beat donne plus de points (+50% perfect, +20% good)
- [ ] Les etoiles apparaissent sur des beats, pas a des moments aleatoires
- [ ] En Flow State, les etoiles sont auto-collectees
- [ ] Le combo ne timeout pas pendant 10s a groove tier 3+
- [ ] Aucune regression sur les tests existants

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes modifiees |
|--------|---------|-----------------|
| MODIFY | `Scripts/Gameplay/BarController.cs` | ~40 lignes (drain pulse + groove regen) |
| MODIFY | `Scripts/Gameplay/ScoreSystem.cs` | ~20 lignes (groove mult + beat accuracy) |
| MODIFY | `Scripts/Gameplay/StarController.cs` | ~60 lignes (quantize + flow auto-collect) |
| MODIFY | `Scripts/Gameplay/ComboSystem.cs` | ~5 lignes (groove timeout) |
| MODIFY | `Scripts/Core/DifficultyManager.cs` | ~10 lignes (raw drain accessor) |
