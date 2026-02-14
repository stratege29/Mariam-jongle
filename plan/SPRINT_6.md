# SPRINT 6 : Progression & Data

> **Objectif** : Le groove et le djembe s'integrent dans la progression, l'equipement, et les objectifs de niveaux
> **Prerequis** : Sprint 1 (GrooveSystem) + Sprint 5 (RhythmPatternData)
> **Debloque** : Playtesting et ajustement des valeurs

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | `GrooveObjective.cs`, `DjembeData.cs`, `GrooveSystemTests.cs` |
| **Fichiers modifies** | `LevelData.cs`, `EquipmentData.cs` |
| **Assets a creer** | 10 RhythmPattern SO, 6 Djembe SO, GrooveObjectives pour World 1 |
| **Resultat** | Les niveaux ont des patterns rythmiques, le joueur debloque des djembes, les objectifs groove existent |

---

## TACHE 6.1 — GrooveObjective.cs (nouveau)

**Fichier** : `Scripts/Data/GrooveObjective.cs`
**Namespace** : `MariamJongle.Data`

### Concept

Un nouveau type d'objectif de niveau base sur le groove :
- "Maintiens 75%+ de groove pendant 30 secondes"
- "Atteins Flow State 3 fois"
- "Termine avec un groove moyen > 60%"

### Implementation

```csharp
[CreateAssetMenu(fileName = "GrooveObjective", menuName = "MariamJongle/Objectives/Groove")]
public class GrooveObjective : LevelObjective
{
    public enum GrooveCondition
    {
        MaintainAbove,       // Groove >= threshold pendant X secondes
        ReachFlowState,      // Atteindre Flow State X fois
        AverageGroove,       // Groove moyen sur le niveau >= threshold
        PerfectBeats,        // X perfect beats au djembe
        ChainCombos          // Realiser X chain combos
    }

    [Header("Groove Objective")]
    public GrooveCondition condition;

    [Header("Threshold")]
    [Range(0f, 100f)]
    public float grooveThreshold = 75f;

    [Header("Target")]
    public int targetCount = 1;             // nombre de fois (flow states, chains, etc.)
    public float targetDuration = 30f;       // duree pour MaintainAbove (secondes)

    // Tracking runtime (non-serialized)
    [System.NonSerialized] public float maintainTimer;
    [System.NonSerialized] public int flowStateCount;
    [System.NonSerialized] public float grooveSum;
    [System.NonSerialized] public int grooveSamples;
    [System.NonSerialized] public int perfectBeatCount;
    [System.NonSerialized] public int chainComboCount;

    public override string GetDescription()
    {
        return condition switch
        {
            GrooveCondition.MaintainAbove =>
                $"Maintiens {grooveThreshold}%+ de groove pendant {targetDuration}s",
            GrooveCondition.ReachFlowState =>
                $"Atteins le Flow State {targetCount} fois",
            GrooveCondition.AverageGroove =>
                $"Groove moyen > {grooveThreshold}%",
            GrooveCondition.PerfectBeats =>
                $"Realise {targetCount} perfect beats",
            GrooveCondition.ChainCombos =>
                $"Realise {targetCount} chain combos",
            _ => "Objectif groove"
        };
    }

    public override float GetProgress()
    {
        return condition switch
        {
            GrooveCondition.MaintainAbove =>
                Mathf.Clamp01(maintainTimer / targetDuration),
            GrooveCondition.ReachFlowState =>
                Mathf.Clamp01((float)flowStateCount / targetCount),
            GrooveCondition.AverageGroove =>
                grooveSamples > 0
                    ? Mathf.Clamp01((grooveSum / grooveSamples) / grooveThreshold)
                    : 0f,
            GrooveCondition.PerfectBeats =>
                Mathf.Clamp01((float)perfectBeatCount / targetCount),
            GrooveCondition.ChainCombos =>
                Mathf.Clamp01((float)chainComboCount / targetCount),
            _ => 0f
        };
    }

    public override bool IsComplete()
    {
        return GetProgress() >= 1f;
    }

    public override void ResetTracking()
    {
        maintainTimer = 0f;
        flowStateCount = 0;
        grooveSum = 0f;
        grooveSamples = 0;
        perfectBeatCount = 0;
        chainComboCount = 0;
    }

    public override float GetDifficultyContribution()
    {
        return condition switch
        {
            GrooveCondition.MaintainAbove => 0.7f,
            GrooveCondition.ReachFlowState => 0.9f,
            GrooveCondition.AverageGroove => 0.5f,
            GrooveCondition.PerfectBeats => 0.6f,
            GrooveCondition.ChainCombos => 0.8f,
            _ => 0.5f
        };
    }

    /// <summary>
    /// Called each frame by LevelManager during gameplay to track groove metrics.
    /// </summary>
    public void UpdateTracking(float currentGroove, float deltaTime)
    {
        // Average groove sampling
        grooveSum += currentGroove;
        grooveSamples++;

        // Maintain above tracking
        if (condition == GrooveCondition.MaintainAbove)
        {
            if (currentGroove >= grooveThreshold)
                maintainTimer += deltaTime;
            // Note: timer doesn't reset on dip — it's cumulative time above threshold
        }
    }

    /// <summary>
    /// Called when Flow State is activated.
    /// </summary>
    public void RecordFlowState()
    {
        flowStateCount++;
    }

    /// <summary>
    /// Called when a perfect beat is hit on the djembe.
    /// </summary>
    public void RecordPerfectBeat()
    {
        perfectBeatCount++;
    }

    /// <summary>
    /// Called when a chain combo is completed.
    /// </summary>
    public void RecordChainCombo()
    {
        chainComboCount++;
    }
}
```

### Integration avec LevelManager

LevelManager.Update() doit appeler `grooveObjective.UpdateTracking()` chaque frame.
LevelManager ecoute les events OnFlowStateActivated, OnDjembeTap("perfect"), OnChainCombo
pour appeler les Record* methods.

---

## TACHE 6.2 — DjembeData.cs (nouveau)

**Fichier** : `Scripts/Data/DjembeData.cs`
**Namespace** : `MariamJongle.Data`

### ScriptableObject

```csharp
[CreateAssetMenu(fileName = "Djembe", menuName = "MariamJongle/Equipment/Djembe")]
public class DjembeData : ScriptableObject
{
    [Header("Identification")]
    public string djembeId;
    public string djembeName;
    public string description;
    public Sprite icon;

    [Header("Rarity")]
    public EquipmentRarity rarity;

    [Header("Stats")]
    [Tooltip("Bonus to perfect window (seconds). 0 = default 100ms")]
    [Range(0f, 0.05f)]
    public float perfectWindowBonus = 0f;          // Ex: +20ms

    [Tooltip("Reduction of groove decay per beat (%). 0 = default")]
    [Range(0f, 50f)]
    public float decayReduction = 0f;              // Ex: -20%

    [Tooltip("Bonus to score on perfect beat (%). 0 = default")]
    [Range(0f, 50f)]
    public float perfectScoreBonus = 0f;           // Ex: +25%

    [Tooltip("Bonus duration for Flow State (seconds). 0 = default 5s")]
    [Range(0f, 5f)]
    public float flowStateDurationBonus = 0f;      // Ex: +3s

    [Tooltip("Minimum groove level (never drops below this). 0 = can drop to 0")]
    [Range(0f, 25f)]
    public float minimumGroove = 0f;               // Ex: 25% (Djembe Griot)

    [Header("Price")]
    public int caurisPrice;
    public bool isPremium;                          // Achat IAP uniquement

    [Header("Unlock")]
    public string unlockCondition;                  // Ex: "World 1, 30 stars"
    public int requiredStars;
    public int requiredWorld;
}
```

### Djembes a creer (SO assets)

| Djembe | Rarity | Effet principal | Prix/Unlock |
|--------|--------|----------------|-------------|
| **Djembe Bois** | Common | Aucun (standard) | Defaut |
| **Djembe Cuir** | Uncommon | Perfect window +20ms | World 1, 30 etoiles |
| **Djembe Metal** | Rare | Groove decay -20% | 500 cauris |
| **Djembe Dore** | Rare | Score on-beat +25% | World 2, 40 etoiles |
| **Djembe Cristal** | Epic | Flow State +3s | World 3, coffre legendaire |
| **Djembe Griot** | Legendary | Groove min 25% (jamais sous 25%) | World 5, 200 etoiles |

### Integration avec GrooveSystem

```csharp
// GrooveSystem doit lire le DjembeData equipe:

public void ApplyDjembeStats(DjembeData djembe)
{
    if (djembe == null) return;

    // Modifier les constantes internes:
    effectivePerfectWindow = BeatTracker.Instance.PerfectWindow + djembe.perfectWindowBonus;
    effectiveDecayRate = DecayPerBeat * (1f - djembe.decayReduction / 100f);
    effectiveFlowDuration = FlowStateDuration + djembe.flowStateDurationBonus;
    effectiveMinGroove = djembe.minimumGroove;
    effectivePerfectScoreBonus = djembe.perfectScoreBonus;
}

// Dans ModifyGroove:
grooveLevel = Mathf.Clamp(grooveLevel + delta, effectiveMinGroove, 100f);
```

---

## TACHE 6.3 — LevelData : Ajouter Rhythm Pattern ref

**Fichier** : `Scripts/Data/LevelData.cs`

### Changements

```csharp
// AJOUTER dans les champs serialized
[Header("Rhythm")]
[Tooltip("Rhythm pattern for the djembe. If null, every beat is a tap beat.")]
public RhythmPatternData rhythmPattern;

[Tooltip("Override BPM for this level. 0 = use DifficultyManager default.")]
[Range(0f, 200f)]
public float overrideBPM;
```

### Integration avec LevelManager

Quand LevelManager.LoadLevel() est appele :

```csharp
// Dans LevelManager.ConfigureLevel(LevelData level):
if (BeatTracker.Instance != null)
{
    BeatTracker.Instance.SetPattern(level.rhythmPattern);
    if (level.overrideBPM > 0f)
        BeatTracker.Instance.SetBPM(level.overrideBPM);
}
```

---

## TACHE 6.4 — EquipmentData : Ajouter EquipmentType.Djembe

**Fichier** : `Scripts/Data/EquipmentData.cs`

### Changements

```csharp
// MODIFIER l'enum EquipmentType
public enum EquipmentType
{
    Ball,
    Shoe,
    Character,
    Environment,
    Djembe           // NOUVEAU
}
```

Le ShopManager et PlayerProgress doivent etre capables de stocker/equiper un djembe.
Le PlayerProgress existant utilise des strings pour les IDs d'equipment,
donc stocker `equippedDjembeId` comme les autres.

---

## TACHE 6.5 — World 1 Level Updates (rhythm patterns)

### Assignation des patterns aux 16 niveaux de World 1

| Niveau | Nom | Pattern | BPM Override | Objectif groove (si ajout) |
|--------|-----|---------|-------------|---------------------------|
| 1-1 | Plateau | `null` (pas de djembe, tutoriel) | 0 (default 90) | - |
| 1-2 | Adjame | `null` (djembe optionnel) | 0 | - |
| 1-3 | Treichville | Noire (tap every beat) | 0 | - |
| 1-4 | Marcory | Noire | 0 | - |
| 1-5 | Koumassi | Blanche (1 sur 2) | 0 | - |
| 1-6 | Port-Bouet | Blanche | 0 | - |
| 1-7 | Yopougon | Syncope | 95 | - |
| 1-8 | Abobo | Syncope | 95 | - |
| 1-9 | Bingerville | Coupe-Decale | 100 | - |
| 1-10 | Songon | Coupe-Decale | 100 | Groove moyen > 40% |
| 1-11 | Anyama | Zouglou | 105 | - |
| 1-12 | Attecoube | Zouglou | 105 | 5 perfect beats |
| 1-13 | Riviera | Double | 110 | Groove moyen > 50% |
| 1-14 | Angre | Triple | 110 | - |
| 1-15 | Cocody | Coupe-Decale | 115 | Maintiens 60%+ groove 20s |
| 1-16 | Pont HKB (Boss) | Multi-pattern (phases) | 90→130 | Atteins Flow State 1 fois |

### Note sur les niveaux 1-1 et 1-2

Le djembe est present visuellement mais :
- Level 1-1 : pas de groove decay, le djembe est un "bonus fun" sans consequence
- Level 1-2 : groove decay tres lent (-0.5/beat au lieu de -2)
- Level 1-3+ : groove decay normal

Ceci permet au joueur de decouvrir le djembe sans pression avant d'etre evalue dessus.

---

## TACHE 6.6 — Tests EditMode

**Fichier** : `Scripts/Tests/Editor/GrooveSystemTests.cs`

### Tests a ecrire

```csharp
[Test] public void GrooveStartsAtZero()
[Test] public void PerfectBeatIncreasesGrooveBy8()
[Test] public void GoodBeatIncreasesGrooveBy3()
[Test] public void MissBeatDecreasesGrooveBy5()
[Test] public void GrooveClampedBetween0And100()
[Test] public void TierTransitionsCorrectly_0To1At25()
[Test] public void TierTransitionsCorrectly_1To2At50()
[Test] public void TierTransitionsCorrectly_2To3At75()
[Test] public void TierTransitionsCorrectly_3To4At100()
[Test] public void DrainMultiplier_Tier0_Returns1()
[Test] public void DrainMultiplier_Tier1_Returns085()
[Test] public void DrainMultiplier_Tier2_Returns075()
[Test] public void DrainMultiplier_Tier3_Returns065()
[Test] public void DrainMultiplier_Tier4_Returns050()
[Test] public void ScoreMultiplier_Tier0_Returns1()
[Test] public void ScoreMultiplier_Tier4_Returns2()
[Test] public void FlowStateActivatesAt100()
[Test] public void AddDirectGrooveWorksCorrectly()
[Test] public void MinimumGrooveEnforced()

// Pattern tests
[Test] public void RhythmPattern_IsTapBeat_ModuloWorks()
[Test] public void RhythmPattern_NullPattern_AlwaysTap()

// GrooveObjective tests
[Test] public void GrooveObjective_MaintainAbove_TracksCorrectly()
[Test] public void GrooveObjective_FlowState_CountsCorrectly()
[Test] public void GrooveObjective_Progress_Returns1WhenComplete()

// DjembeData tests
[Test] public void DjembeData_PerfectWindowBonus_AppliesCorrectly()
[Test] public void DjembeData_DecayReduction_AppliesCorrectly()
[Test] public void DjembeData_MinimumGroove_Enforced()
```

---

## TACHE 6.7 — Resume des SO Assets a creer

### RhythmPattern ScriptableObjects (10)

```
Assets/_Project/ScriptableObjects/RhythmPatterns/
├── Pattern_Noire.asset            [T]
├── Pattern_Blanche.asset          [T, -]
├── Pattern_Syncope.asset          [-, T, -, T]
├── Pattern_CoupeDecale.asset      [T, -, T, T]
├── Pattern_Zouglou.asset          [T, T, -, T]
├── Pattern_Double.asset           [T, T, -, -]
├── Pattern_Triple.asset           [T, T, T, -]
├── Pattern_Afrobeat.asset         [T, -, T, -, T, T, -, T]
├── Pattern_DjembeSolo.asset       [T, T, T, T, -, T, T, -]
└── Pattern_Chaos.asset            [T, -, T, T, T, -, -, T]
```

### Djembe Equipment ScriptableObjects (6)

```
Assets/_Project/ScriptableObjects/Equipment/Djembes/
├── Djembe_Bois.asset
├── Djembe_Cuir.asset
├── Djembe_Metal.asset
├── Djembe_Dore.asset
├── Djembe_Cristal.asset
└── Djembe_Griot.asset
```

### GrooveObjective ScriptableObjects (pour World 1)

```
Assets/_Project/ScriptableObjects/Objectives/
├── Groove_AvgAbove40.asset        (Groove moyen > 40%)
├── Groove_AvgAbove50.asset        (Groove moyen > 50%)
├── Groove_Perfect5.asset          (5 perfect beats)
├── Groove_Maintain60_20s.asset    (Maintiens 60%+ pendant 20s)
└── Groove_FlowState1.asset        (Atteins Flow State 1 fois)
```

---

## CRITERES DE COMPLETION

- [ ] GrooveObjective fonctionne et track les 5 conditions
- [ ] DjembeData SO avec 6 djembes definis
- [ ] EquipmentType inclut Djembe
- [ ] LevelData a les champs rhythmPattern et overrideBPM
- [ ] Les 16 niveaux World 1 ont un rhythmPattern assigne
- [ ] 10 RhythmPattern SO crees
- [ ] 5 GrooveObjective SO crees et assignes aux niveaux 1-10 a 1-16
- [ ] 25+ tests EditMode passent
- [ ] Aucune regression sur les tests existants

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes estimees |
|--------|---------|----------------|
| CREATE | `Scripts/Data/GrooveObjective.cs` | ~150 |
| CREATE | `Scripts/Data/DjembeData.cs` | ~60 |
| CREATE | `Scripts/Tests/Editor/GrooveSystemTests.cs` | ~200 |
| MODIFY | `Scripts/Data/LevelData.cs` | +10 lignes |
| MODIFY | `Scripts/Data/EquipmentData.cs` | +1 ligne (enum) |

### Assets a creer (code-only, CreateAssetMenu)

| Type | Quantite | Dossier |
|------|----------|---------|
| RhythmPatternData | 10 | ScriptableObjects/RhythmPatterns/ |
| DjembeData | 6 | ScriptableObjects/Equipment/Djembes/ |
| GrooveObjective | 5 | ScriptableObjects/Objectives/ |

---

## POST-SPRINT 6 : PROCHAINES ETAPES

Apres les 6 sprints, le gameplay est code-complete pour la vision 9/10.
Les prochaines etapes sont :

1. **Playtesting** : Ajuster les valeurs (groove gains/losses, drain multipliers, pattern difficulty)
2. **Scene setup** : Positionner le DjembeButton dans le Canvas de la scene Gameplay
3. **Audio assets** : Creer les sons de djembe et les stingers groove
4. **VFX assets** : Creer les prefabs particules pour les tiers de groove
5. **Animation assets** : Creer les blend trees Mariam pour les groove tiers
6. **Worlds 2-6** : Assigner des patterns plus complexes aux mondes suivants
