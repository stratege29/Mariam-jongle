# PLAN GAME LEVEL — Differentiation Visuelle & Gameplay des 16 Niveaux

> **Objectif** : Chaque niveau doit se sentir unique visuellement et en gameplay. Le joueur doit percevoir une progression claire du debut (tutoriel) a la fin (boss).
> **Prerequis** : Sprints 1-4 completes (Beat, Groove, Djembe, StarPatterns, Boss)
> **Fichiers impactes** : ~15 fichiers modifies, ~3 nouveaux

---

## TABLE DES MATIERES

1. [Membres invisibles quand desactives](#1-membres-invisibles-quand-desactives)
2. [Palette de couleur par zone de progression](#2-palette-de-couleur-par-zone-de-progression)
3. [Texte d'intro du nom de quartier](#3-texte-dintro-du-nom-de-quartier)
4. [Mode indulgent pour les premiers niveaux](#4-mode-indulgent-pour-les-premiers-niveaux)
5. [Implementation des SpeedTypes](#5-implementation-des-speedtypes)
6. [Moment de la journee (TimeOfDay)](#6-moment-de-la-journee-timeofday)
7. [Mecaniques progressives par niveau](#7-mecaniques-progressives-par-niveau)
8. [Particules de fond progressives](#8-particules-de-fond-progressives)
9. [Vignette dynamique](#9-vignette-dynamique)
10. [Animation d'entree des membres](#10-animation-dentree-des-membres)

---

## RESUME DES FICHIERS

| Element | Nouveaux fichiers | Fichiers modifies |
|---------|------------------|-------------------|
| 1. Membres invisibles | — | `LevelManager.cs`, `UIManager.cs`, `GameButtonUI.cs` |
| 2. Palette couleur | — | `LevelData.cs`, `BarController.cs`, `GameButtonUI.cs` |
| 3. Intro quartier | `LevelIntroUI.cs` | `UIManager.cs`, `GameManager.cs`, `GameEvents.cs` |
| 4. Mode indulgent | — | `LevelData.cs`, `BarController.cs`, `ScoreSystem.cs`, `GameManager.cs` |
| 5. SpeedTypes | `SpeedTypeController.cs` | `DifficultyManager.cs`, `LevelData.cs`, `BarController.cs`, `GameEvents.cs` |
| 6. TimeOfDay | — | `LevelData.cs`, `EnvironmentData.cs`, `LevelManager.cs` |
| 7. Mecaniques progressives | — | `LevelData.cs`, `FatigueSystem.cs`, `ComboSystem.cs`, `LevelManager.cs` |
| 8. Particules fond | `BackgroundParticleController.cs` | `LevelData.cs`, `UIManager.cs` |
| 9. Vignette | `VignetteController.cs` | `DifficultyManager.cs`, `GameEvents.cs` |
| 10. Animation membres | — | `GameButtonUI.cs`, `UIManager.cs`, `LevelManager.cs` |

---

## 1. MEMBRES INVISIBLES QUAND DESACTIVES

### Probleme actuel
`LevelManager.ConfigureBarConstraints()` appelle `bar.SetBarActive(false)` ce qui empeche le drain, mais le bloc membre (barre + bouton + icone) reste visible a l'ecran. Au niveau 1-1 le joueur voit 3 blocs dont 2 sont inutiles.

### Solution
Cacher completement le **GameObject parent** du bloc membre desactive et reorganiser le layout.

### Fichiers a modifier

#### 1.1 — LevelManager.cs
**Methode** : `ConfigureBarConstraints()`

Remplacer :
```csharp
bar.SetBarActive(currentLevel.piedEnabled);
```
Par :
```csharp
bar.SetBarActive(currentLevel.piedEnabled);
bar.SetBlockVisible(currentLevel.piedEnabled);
```

Ajouter un appel pour reorganiser le layout apres la configuration :
```csharp
private void ConfigureBarConstraints()
{
    if (GameManager.Instance == null) return;
    BarController[] bars = GameManager.Instance.Bars;
    if (bars == null) return;

    int activeMemberCount = 0;

    foreach (var bar in bars)
    {
        if (bar == null || bar.MemberName == "bonus") continue;

        bool enabled = bar.MemberName switch
        {
            "pied"   => currentLevel.piedEnabled,
            "tete"   => currentLevel.teteEnabled,
            "epaule" => currentLevel.epauleEnabled,
            _        => true
        };

        bar.SetBarActive(enabled);
        bar.SetBlockVisible(enabled);
        if (enabled) activeMemberCount++;
    }

    // Notify UI to reorganize layout
    GameEvents.FireMemberLayoutChanged(activeMemberCount);
}
```

#### 1.2 — BarController.cs
**Nouveau champ** :
```csharp
[Header("Block Root")]
[SerializeField] private GameObject blockRoot; // Parent GO contenant barre + bouton + icone
```

**Nouvelle methode** :
```csharp
/// <summary>
/// Hides or shows the entire member block (bar + button + icon).
/// Different from SetBarActive which only stops drain logic.
/// </summary>
public void SetBlockVisible(bool visible)
{
    if (blockRoot != null)
        blockRoot.SetActive(visible);
    else
        gameObject.SetActive(visible);
}
```

#### 1.3 — GameEvents.cs
**Nouvel event** :
```csharp
public static event Action<int> OnMemberLayoutChanged;
public static void FireMemberLayoutChanged(int activeCount) => OnMemberLayoutChanged?.Invoke(activeCount);
```

#### 1.4 — UIManager.cs
**Ecouter** `OnMemberLayoutChanged` pour reorganiser le layout :
```csharp
private void HandleMemberLayoutChanged(int activeCount)
{
    // Reorganize member blocks based on count:
    // 1 member: center horizontally
    // 2 members: space evenly
    // 3 members: default layout (already set in prefab)
    LayoutMemberBlocks(activeCount);
}

private void LayoutMemberBlocks(int activeCount)
{
    // Use HorizontalLayoutGroup or manual RectTransform positioning
    // to space active members evenly across the control area
    if (controlsPanel == null) return;

    var layoutGroup = controlsPanel.GetComponent<HorizontalLayoutGroup>();
    if (layoutGroup != null)
    {
        // HorizontalLayoutGroup handles spacing automatically
        // when children are SetActive(false)
        LayoutRebuilder.ForceRebuildLayoutImmediate(controlsPanel.GetComponent<RectTransform>());
    }
}
```

### Configuration par niveau (deja en place)
| Niveau | piedEnabled | teteEnabled | epauleEnabled | Blocs visibles |
|--------|------------|------------|---------------|----------------|
| 1-1    | true       | false      | false         | 1 (Pied)       |
| 1-2    | true       | true       | false         | 2 (Pied+Tete)  |
| 1-8    | true       | true       | false         | 2 (Pied+Tete)  |
| 1-14   | true       | false      | true          | 2 (Pied+Epaule)|
| Autres | true       | true       | true          | 3 (Tous)       |

### Prefab requirement
Le prefab de chaque membre doit avoir un `blockRoot` parent :
```
Member_Pied (blockRoot) ← reference dans BarController.blockRoot
  ├── Background (Image)
  ├── Icon (Image - sprite pied)
  ├── BarSegments (10x Image)
  ├── StarBadge (Image)
  └── GameButtonUI (Button)
```

---

## 2. PALETTE DE COULEUR PAR ZONE DE PROGRESSION

### Probleme actuel
Toutes les barres ont la meme couleur de base (cachee au `Start()` depuis le premier segment). Aucune variation visuelle entre niveaux.

### Solution
Ajouter un `Color barTintColor` dans `LevelData` et l'appliquer aux segments et au bouton au demarrage du niveau.

### Fichiers a modifier

#### 2.1 — LevelData.cs
**Nouveaux champs** dans la section `[Header("Visual")]` (a creer) :
```csharp
[Header("Visual Identity")]
[Tooltip("Couleur dominante des barres pour ce niveau")]
public Color barTintColor = new Color(0.2f, 0.8f, 0.4f); // vert par defaut

[Tooltip("Couleur d'accent (flash, particules, UI highlights)")]
public Color accentColor = Color.white;

[Tooltip("Couleur du fond du bouton")]
public Color buttonBaseColor = new Color(0.15f, 0.15f, 0.2f);
```

#### 2.2 — BarController.cs
**Nouvelle methode** :
```csharp
/// <summary>
/// Applies a level-specific tint to all bar segments.
/// Called by LevelManager after loading a level.
/// </summary>
public void ApplyLevelTint(Color tintColor)
{
    segmentBaseColor = tintColor;
    UpdateSegmentVisuals();
}
```

#### 2.3 — GameButtonUI.cs
**Nouvelle methode** :
```csharp
/// <summary>
/// Applies level-specific colors to the button.
/// </summary>
public void ApplyLevelColors(Color baseColor, Color accentColor)
{
    normalColor = baseColor;
    if (buttonImage != null)
        buttonImage.color = baseColor;
}
```

#### 2.4 — LevelManager.cs
**Dans `StartLevel()`**, apres `ConfigureBarConstraints()` :
```csharp
// Apply visual identity
ApplyLevelVisuals();

private void ApplyLevelVisuals()
{
    if (currentLevel == null) return;
    if (GameManager.Instance == null) return;

    BarController[] bars = GameManager.Instance.Bars;
    if (bars == null) return;

    foreach (var bar in bars)
    {
        if (bar == null) continue;
        bar.ApplyLevelTint(currentLevel.barTintColor);

        // Also tint the GameButtonUI on the same or child GO
        var button = bar.GetComponent<GameButtonUI>();
        if (button == null) button = bar.GetComponentInChildren<GameButtonUI>();
        if (button != null)
            button.ApplyLevelColors(currentLevel.buttonBaseColor, currentLevel.accentColor);
    }
}
```

### Palettes par zone

| Zone | Niveaux | barTintColor | accentColor | buttonBaseColor |
|------|---------|-------------|-------------|-----------------|
| Tutoriel | 1-1 a 1-3 | `(0.35, 0.85, 0.45)` vert doux | `(0.5, 1, 0.6)` | `(0.12, 0.18, 0.12)` |
| Apprentissage | 1-4 a 1-6 | `(0.3, 0.7, 0.95)` bleu cyan | `(0.4, 0.85, 1)` | `(0.1, 0.15, 0.2)` |
| Challenge | 1-7 a 1-10 | `(0.7, 0.35, 0.9)` violet | `(0.85, 0.5, 1)` | `(0.18, 0.1, 0.22)` |
| Expert | 1-11 a 1-13 | `(0.95, 0.65, 0.2)` orange ambre | `(1, 0.8, 0.3)` | `(0.22, 0.15, 0.08)` |
| Maitre/Boss | 1-14 a 1-16 | `(0.95, 0.25, 0.2)` rouge/or | `(1, 0.85, 0.15)` | `(0.25, 0.08, 0.08)` |

### Mise a jour des 16 assets .asset
Chaque fichier Level_1_X_*.asset doit recevoir les 3 nouveaux champs avec les valeurs de la zone correspondante. Faire via script Editor ou manuellement.

---

## 3. TEXTE D'INTRO DU NOM DE QUARTIER

### Probleme actuel
Le niveau demarre directement sans transition. Le joueur ne sait pas ou il est ni quel est l'objectif.

### Solution
Creer un `LevelIntroUI` qui affiche le nom du quartier, l'objectif et le numero de niveau avec une animation DOTween avant de lancer le jeu.

### Nouveaux fichiers

#### 3.1 — LevelIntroUI.cs (nouveau)
**Emplacement** : `Scripts/UI/LevelIntroUI.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Displays a brief level introduction overlay:
    /// level number, neighborhood name, and objective icon.
    /// Plays a 2-second animation then signals GameManager to start.
    /// </summary>
    public class LevelIntroUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform containerRect;

        [Header("Text")]
        [SerializeField] private TMPro.TextMeshProUGUI levelNumberText;  // "1-3"
        [SerializeField] private TMPro.TextMeshProUGUI locationNameText; // "TREICHVILLE"
        [SerializeField] private TMPro.TextMeshProUGUI descriptionText;  // "Maitrise les 3 membres"
        [SerializeField] private TMPro.TextMeshProUGUI objectiveLabel;   // "Score: 1000" ou "Survive: 60s"

        [Header("Icons")]
        [SerializeField] private Image objectiveIcon; // icone selon type d'objectif
        [SerializeField] private Sprite scoreIcon;
        [SerializeField] private Sprite survivalIcon;
        [SerializeField] private Sprite comboIcon;
        [SerializeField] private Sprite memberIcon;
        [SerializeField] private Sprite perfectIcon;
        [SerializeField] private Sprite bossIcon;

        [Header("Timing")]
        [SerializeField] private float introDuration = 2.5f;
        [SerializeField] private float fadeInTime = 0.3f;
        [SerializeField] private float holdTime = 1.5f;
        [SerializeField] private float fadeOutTime = 0.5f;

        private void OnEnable()
        {
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            if (level == null) return;

            // Populate text
            levelNumberText.text = level.levelId;
            locationNameText.text = level.locationName.ToUpper();
            descriptionText.text = level.description;

            // Objective label + icon
            SetObjectiveDisplay(level);

            // Apply level accent color to location name
            locationNameText.color = level.accentColor;

            // Play intro animation
            PlayIntroSequence();
        }

        private void SetObjectiveDisplay(LevelData level)
        {
            // Choose icon and label based on level type
            Sprite icon = level.levelType switch
            {
                LevelType.Score      => scoreIcon,
                LevelType.Survival   => survivalIcon,
                LevelType.Combo      => comboIcon,
                LevelType.Member     => memberIcon,
                LevelType.Constraint => perfectIcon,
                LevelType.Boss       => bossIcon,
                _                    => scoreIcon
            };

            if (objectiveIcon != null) objectiveIcon.sprite = icon;

            // Label from objective or legacy
            if (level.objective != null)
            {
                objectiveLabel.text = level.objective.GetDisplayText();
            }
            else
            {
                objectiveLabel.text = level.levelType switch
                {
                    LevelType.Score    => $"Score: {level.targetScore}",
                    LevelType.Survival => $"Survie: {level.targetTime}s",
                    LevelType.Combo    => $"Etoiles: {level.targetStars}",
                    LevelType.Member   => $"Focus: {level.targetMember}",
                    LevelType.Boss     => "BOSS",
                    _                  => ""
                };
            }
        }

        private void PlayIntroSequence()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(true);

            // Location name starts off-screen (from left)
            Vector2 originalPos = containerRect.anchoredPosition;
            containerRect.anchoredPosition = originalPos + Vector2.left * 400f;

            Sequence seq = DOTween.Sequence();

            // Fade in + slide
            seq.Append(canvasGroup.DOFade(1f, fadeInTime));
            seq.Join(containerRect.DOAnchorPos(originalPos, fadeInTime).SetEase(Ease.OutCubic));

            // Hold
            seq.AppendInterval(holdTime);

            // Fade out
            seq.Append(canvasGroup.DOFade(0f, fadeOutTime));

            // Signal game can start
            seq.OnComplete(() =>
            {
                canvasGroup.gameObject.SetActive(false);
                GameEvents.FireLevelIntroComplete();
            });
        }
    }
}
```

#### 3.2 — GameEvents.cs
**Nouveaux events** :
```csharp
// --- Level Intro ---
public static event Action OnLevelIntroComplete;
public static void FireLevelIntroComplete() => OnLevelIntroComplete?.Invoke();
```

#### 3.3 — GameManager.cs
**Modification de `StartGame()`** :
Actuellement `StartGame()` appelle `SetState(GameState.Playing)` immediatement. Avec l'intro, le flux devient :

```csharp
public void StartGame()
{
    // ... reset systems (inchange) ...

    // Load and configure level
    if (LevelManager.Instance != null)
    {
        LevelManager.Instance.LoadCurrentLevel();
        LevelManager.Instance.StartLevel();
    }

    if (FatigueSystem.Instance != null) FatigueSystem.Instance.ResetState();

    // Check if LevelIntroUI exists in scene
    var introUI = FindFirstObjectByType<LevelIntroUI>();
    if (introUI != null)
    {
        // Set a waiting state — intro plays, then we switch to Playing
        SetState(GameState.Countdown); // ou un nouvel etat
        GameEvents.OnLevelIntroComplete += HandleIntroComplete;
    }
    else
    {
        // No intro UI — start immediately (backwards compatible)
        SetState(GameState.Playing);
        GameEvents.FireGameStart();
    }
}

private void HandleIntroComplete()
{
    GameEvents.OnLevelIntroComplete -= HandleIntroComplete;
    SetState(GameState.Playing);
    GameEvents.FireGameStart();
}
```

**Note** : Ajouter `Countdown` (ou `Intro`) au `GameState` enum si necessaire, ou reutiliser `Menu` temporairement.

#### 3.4 — UIManager.cs
Ajouter le panel `levelIntroPanel` a la liste des panels geres et le montrer pendant l'etat Countdown/Intro.

### Prefab requirement
Creer un prefab `LevelIntroOverlay` :
```
LevelIntroOverlay (CanvasGroup)
  ├── Background (Image, noir semi-transparent alpha 0.7)
  ├── Container (RectTransform, centre)
  │   ├── LevelNumber (TMP - "1-3", petit, gris)
  │   ├── LocationName (TMP - "TREICHVILLE", grand, bold, accent color)
  │   ├── Description (TMP - italique, blanc)
  │   └── ObjectiveRow (Horizontal)
  │       ├── ObjectiveIcon (Image 48x48)
  │       └── ObjectiveLabel (TMP - "Score: 1000")
  └── (pas d'interaction, juste visuel)
```

---

## 4. MODE INDULGENT POUR LES PREMIERS NIVEAUX

### Probleme actuel
Barre vide = game over instantane, meme au tout premier niveau. Trop punitif pour l'apprentissage.

### Solution
Pour les niveaux 1-1 a 1-3, quand une barre atteint 0%, elle ne declenche pas le game over. A la place : penalite de score + barre qui se recharge automatiquement a 30% apres 1s.

### Fichiers a modifier

#### 4.1 — LevelData.cs
**Nouveau champ** :
```csharp
[Header("Forgiving Mode")]
[Tooltip("Si true, barre vide = penalite de score au lieu de game over")]
public bool forgivingMode = false;

[Tooltip("Valeur de recharge auto apres depletion (% de la barre)")]
[Range(10f, 50f)]
public float forgivingRefillPercent = 30f;

[Tooltip("Temps de cooldown avant recharge auto (secondes)")]
[Range(0.5f, 3f)]
public float forgivingCooldown = 1f;

[Tooltip("Penalite de score quand une barre se vide")]
[Range(0, 500)]
public int forgivingScorePenalty = 50;
```

#### 4.2 — BarController.cs
**Modifier `ApplyBeatDrain()`** — remplacer le game over direct :

```csharp
private void ApplyBeatDrain()
{
    if (!isActive || memberName == "bonus") return;

    // Passive regen (inchange)
    if (GrooveSystem.Instance != null && GrooveSystem.Instance.GrooveTier >= 3)
    {
        float regen = GrooveSystem.Instance.IsFlowState ? 2f : 1f;
        SetValue(currentValue + regen);
    }

    if (accumulatedDrain <= 0f) return;

    SetValue(currentValue - accumulatedDrain);
    accumulatedDrain = 0f;

    if (currentValue <= 0f && !isDepleted)
    {
        isDepleted = true;
        GameEvents.FireBarDepleted(memberName);

        // Check forgiving mode
        if (IsForgivingMode())
        {
            HandleForgivingDepletion();
        }
        else
        {
            GameManager.Instance.TriggerGameOver();
        }
    }
}

private bool IsForgivingMode()
{
    return LevelManager.Instance != null
        && LevelManager.Instance.CurrentLevel != null
        && LevelManager.Instance.CurrentLevel.forgivingMode;
}

private void HandleForgivingDepletion()
{
    var level = LevelManager.Instance.CurrentLevel;

    // Score penalty
    GameEvents.FireScorePenalty(level.forgivingScorePenalty);

    // Visual feedback: flash red + shake
    GameEvents.FireForgivingDepletion(memberName);

    // Auto-refill after cooldown
    StartCoroutine(ForgivingRefillCoroutine(
        level.forgivingRefillPercent,
        level.forgivingCooldown
    ));
}

private System.Collections.IEnumerator ForgivingRefillCoroutine(float refillPercent, float cooldown)
{
    // Barre reste a 0 pendant le cooldown (visuellement "morte")
    yield return new WaitForSeconds(cooldown);

    isDepleted = false;
    SetValue(refillPercent);
}
```

#### 4.3 — GameEvents.cs
**Nouveaux events** :
```csharp
public static event Action<int> OnScorePenalty;
public static void FireScorePenalty(int amount) => OnScorePenalty?.Invoke(amount);

public static event Action<string> OnForgivingDepletion;
public static void FireForgivingDepletion(string member) => OnForgivingDepletion?.Invoke(member);
```

#### 4.4 — ScoreSystem.cs
**Ecouter** `OnScorePenalty` :
```csharp
private void OnEnable()
{
    // ... existant ...
    GameEvents.OnScorePenalty += HandleScorePenalty;
}

private void HandleScorePenalty(int amount)
{
    currentScore = Mathf.Max(0, currentScore - amount);
    GameEvents.FireScoreChanged(currentScore);
    GameEvents.FireScorePopup(-amount, "PENALTY");
}
```

### Configuration par niveau
| Niveau | forgivingMode | refillPercent | cooldown | scorePenalty |
|--------|:------------:|:------------:|:--------:|:----------:|
| 1-1    | true         | 40%          | 0.8s     | 30         |
| 1-2    | true         | 35%          | 1.0s     | 40         |
| 1-3    | true         | 30%          | 1.2s     | 50         |
| 1-4+   | false        | —            | —        | —          |

---

## 5. IMPLEMENTATION DES SPEEDTYPES

### Probleme actuel
L'enum `SpeedType` (Constant, Staggered, Wave, Burst, Progressive, Inverse) existe dans `LevelData.cs` mais aucune logique ne l'implemente. `DifficultyManager.UpdateSpeedMultiplier()` utilise uniquement une rampe lineaire globale.

### Solution
Creer un `SpeedTypeController` qui module le speed multiplier selon le type choisi.

### Nouveaux fichiers

#### 5.1 — SpeedTypeController.cs (nouveau)
**Emplacement** : `Scripts/Gameplay/SpeedTypeController.cs`

```csharp
using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Modulates the drain speed multiplier based on the level's SpeedType.
    /// Called each frame by DifficultyManager after base speed calculation.
    /// </summary>
    public class SpeedTypeController : Singleton<SpeedTypeController>
    {
        // Runtime
        private SpeedType currentType = SpeedType.Constant;
        private float levelBaseSpeed = 1f;
        private float gameTime;

        // Burst state
        private bool isBursting;
        private float burstTimer;
        private float nextBurstTime;
        private const float BurstDuration = 3f;
        private const float BurstMultiplier = 1.8f;
        private const float BurstInterval = 15f;
        private const float BurstWarningTime = 1.5f;

        // Wave state
        private const float WavePeriod = 8f;
        private const float WaveAmplitude = 0.3f; // ±0.3x around base

        public bool IsBursting => isBursting;

        /// <summary>
        /// Configure for a new level.
        /// </summary>
        public void Configure(SpeedType type, float baseSpeed)
        {
            currentType = type;
            levelBaseSpeed = baseSpeed;
            gameTime = 0f;
            isBursting = false;
            burstTimer = 0f;
            nextBurstTime = BurstInterval;
        }

        /// <summary>
        /// Returns the modified speed multiplier for this frame.
        /// Called by DifficultyManager.UpdateSpeedMultiplier().
        /// </summary>
        public float GetModifiedSpeed(float baseMultiplier, float deltaTime)
        {
            gameTime += deltaTime;

            return currentType switch
            {
                SpeedType.Constant    => baseMultiplier,
                SpeedType.Staggered   => baseMultiplier, // Staggered is per-member, handled in GetMemberDrainRate
                SpeedType.Wave        => CalculateWaveSpeed(baseMultiplier),
                SpeedType.Burst       => CalculateBurstSpeed(baseMultiplier),
                SpeedType.Progressive => CalculateProgressiveSpeed(baseMultiplier),
                SpeedType.Inverse     => CalculateInverseSpeed(baseMultiplier),
                _                     => baseMultiplier
            };
        }

        /// <summary>
        /// For Staggered type: returns a per-member multiplier.
        /// Pied = slow (0.8x), Tete = normal (1.0x), Epaule = fast (1.2x).
        /// </summary>
        public float GetStaggeredMemberMultiplier(string member)
        {
            if (currentType != SpeedType.Staggered) return 1f;

            return member switch
            {
                "pied"   => 0.8f,
                "tete"   => 1.0f,
                "epaule" => 1.3f,
                _        => 1f
            };
        }

        private float CalculateWaveSpeed(float baseMultiplier)
        {
            // Sinus wave: speed oscillates between (base - amplitude) and (base + amplitude)
            float wave = Mathf.Sin(gameTime * (2f * Mathf.PI / WavePeriod));
            return baseMultiplier + (wave * WaveAmplitude * levelBaseSpeed);
        }

        private float CalculateBurstSpeed(float baseMultiplier)
        {
            if (isBursting)
            {
                burstTimer -= Time.deltaTime;
                if (burstTimer <= 0f)
                {
                    isBursting = false;
                    nextBurstTime = gameTime + BurstInterval;
                    GameEvents.FireSpeedBurstEnded();
                }
                return baseMultiplier * BurstMultiplier;
            }

            // Warning before burst
            if (gameTime >= nextBurstTime - BurstWarningTime && gameTime < nextBurstTime)
            {
                GameEvents.FireSpeedBurstWarning(nextBurstTime - gameTime);
            }

            // Trigger burst
            if (gameTime >= nextBurstTime)
            {
                isBursting = true;
                burstTimer = BurstDuration;
                GameEvents.FireSpeedBurstStarted();
                return baseMultiplier * BurstMultiplier;
            }

            return baseMultiplier;
        }

        private float CalculateProgressiveSpeed(float baseMultiplier)
        {
            // Starts at 0.6x of base, linearly reaches 1.4x at maxDuration
            float maxDuration = 60f;
            if (LevelManager.Instance?.CurrentLevel != null)
                maxDuration = LevelManager.Instance.CurrentLevel.maxDuration;

            float t = Mathf.Clamp01(gameTime / maxDuration);
            float progressiveMultiplier = Mathf.Lerp(0.6f, 1.4f, t);
            return baseMultiplier * progressiveMultiplier;
        }

        private float CalculateInverseSpeed(float baseMultiplier)
        {
            // Starts at 1.4x, decreases to 0.6x at maxDuration
            float maxDuration = 60f;
            if (LevelManager.Instance?.CurrentLevel != null)
                maxDuration = LevelManager.Instance.CurrentLevel.maxDuration;

            float t = Mathf.Clamp01(gameTime / maxDuration);
            float inverseMultiplier = Mathf.Lerp(1.4f, 0.6f, t);
            return baseMultiplier * inverseMultiplier;
        }

        public void ResetState()
        {
            gameTime = 0f;
            isBursting = false;
            burstTimer = 0f;
            nextBurstTime = BurstInterval;
        }
    }
}
```

#### 5.2 — GameEvents.cs
**Nouveaux events (Burst)** :
```csharp
// --- Speed Burst ---
public static event Action OnSpeedBurstStarted;
public static void FireSpeedBurstStarted() => OnSpeedBurstStarted?.Invoke();

public static event Action OnSpeedBurstEnded;
public static void FireSpeedBurstEnded() => OnSpeedBurstEnded?.Invoke();

public static event Action<float> OnSpeedBurstWarning; // secondes restantes avant burst
public static void FireSpeedBurstWarning(float secondsLeft) => OnSpeedBurstWarning?.Invoke(secondsLeft);
```

#### 5.3 — DifficultyManager.cs
**Modifier `UpdateSpeedMultiplier()`** pour deleguer au SpeedTypeController :

```csharp
[SerializeField] private SpeedTypeController speedTypeController;

private void UpdateSpeedMultiplier()
{
    if (gameData == null) return;

    float newMultiplier = Mathf.Min(
        gameData.baseSpeedMultiplier + (gameTime * gameData.speedIncreaseRate),
        gameData.maxSpeedMultiplier
    );

    // Apply SpeedType modulation
    if (speedTypeController != null)
    {
        newMultiplier = speedTypeController.GetModifiedSpeed(newMultiplier, Time.deltaTime);
    }

    if (!Mathf.Approximately(newMultiplier, currentSpeedMultiplier))
    {
        currentSpeedMultiplier = newMultiplier;
        GameEvents.FireSpeedMultiplierChanged(currentSpeedMultiplier);
    }
}
```

**Modifier `GetMemberDrainRate()`** pour le mode Staggered :
```csharp
public float GetMemberDrainRate(string member)
{
    if (gameData == null) return 12f;

    float baseRate = member switch
    {
        "pied"   => gameData.piedDrainRate,
        "tete"   => gameData.teteDrainRate,
        "epaule" => gameData.epauleDrainRate,
        _        => 12f
    };

    float staggered = 1f;
    if (speedTypeController != null)
        staggered = speedTypeController.GetStaggeredMemberMultiplier(member);

    return baseRate * currentSpeedMultiplier * staggered;
}
```

#### 5.4 — LevelManager.cs
**Dans `StartLevel()`**, configurer le SpeedTypeController :
```csharp
if (SpeedTypeController.Instance != null)
{
    SpeedTypeController.Instance.Configure(currentLevel.speedType, currentLevel.baseSpeedMultiplier);
}
```

### Utilisation par niveau
| Niveau | SpeedType | Effet percu |
|--------|-----------|-------------|
| 1-1 a 1-3 | Constant | Stable, previsible |
| 1-4 | Staggered | Epaule drain vite, pied drain lent → apprend la priorite |
| 1-5 | Staggered | Idem mais plus rapide |
| 1-6 | Staggered | Focus pied + vitesses inegales |
| 1-9 | Staggered | Survie avec vitesses differentes |
| 1-10 | **Burst** | Periodes calmes puis accelerations soudaines avec warning |
| 1-15 | Staggered | Sprint final avec asymetrie |
| 1-16 | **Burst** | Boss avec bursts imprevisibles |

---

## 6. MOMENT DE LA JOURNEE (TIMEOFDAY)

### Probleme actuel
Les 16 niveaux utilisent le meme `EnvironmentData` Abidjan sans variation visuelle de fond, ciel ou eclairage.

### Solution
Ajouter un enum `TimeOfDay` dans `LevelData` qui pilote les couleurs de ciel, lumiere ambiante et intensite lumineuse. Le meme `EnvironmentData` Abidjan est reutilise mais les couleurs sont overridees par le `TimeOfDay`.

### Fichiers a modifier

#### 6.1 — LevelData.cs
**Nouveau champ et enum** :
```csharp
[Header("Time of Day")]
[Tooltip("Moment de la journee — affecte ciel, lumiere, ambiance")]
public TimeOfDay timeOfDay = TimeOfDay.Morning;

// --- Enum (dans le meme fichier ou dans un fichier separe) ---
public enum TimeOfDay
{
    [Tooltip("Ciel bleu clair, lumiere douce et chaude")]
    Morning,
    [Tooltip("Ciel orange, ombres longues, lumiere chaude intense")]
    Afternoon,
    [Tooltip("Ciel rouge/violet, lumiere chaude basse")]
    Sunset,
    [Tooltip("Ciel sombre, lumieres de ville, ambiance neon")]
    Night,
    [Tooltip("Nuit avec eclairs et pluie, ambiance dramatique")]
    Storm
}
```

#### 6.2 — EnvironmentData.cs (ou un nouveau helper)
Ajouter une methode statique qui retourne les parametres visuels par `TimeOfDay` :

```csharp
/// <summary>
/// Returns sky/ambient/light settings for a given time of day.
/// </summary>
public static TimeOfDaySettings GetTimeOfDaySettings(TimeOfDay tod)
{
    return tod switch
    {
        TimeOfDay.Morning => new TimeOfDaySettings
        {
            skyColor = new Color(0.55f, 0.8f, 1f),
            ambientColor = new Color(0.9f, 0.85f, 0.75f),
            lightIntensity = 1.0f,
            lightColor = new Color(1f, 0.95f, 0.85f),
            fogDensity = 0f,
            fogColor = Color.white
        },
        TimeOfDay.Afternoon => new TimeOfDaySettings
        {
            skyColor = new Color(0.95f, 0.65f, 0.3f),
            ambientColor = new Color(1f, 0.8f, 0.5f),
            lightIntensity = 1.2f,
            lightColor = new Color(1f, 0.85f, 0.6f),
            fogDensity = 0.01f,
            fogColor = new Color(1f, 0.9f, 0.7f)
        },
        TimeOfDay.Sunset => new TimeOfDaySettings
        {
            skyColor = new Color(0.6f, 0.2f, 0.4f),
            ambientColor = new Color(0.8f, 0.4f, 0.35f),
            lightIntensity = 0.8f,
            lightColor = new Color(1f, 0.5f, 0.3f),
            fogDensity = 0.02f,
            fogColor = new Color(0.6f, 0.3f, 0.3f)
        },
        TimeOfDay.Night => new TimeOfDaySettings
        {
            skyColor = new Color(0.05f, 0.05f, 0.15f),
            ambientColor = new Color(0.15f, 0.15f, 0.3f),
            lightIntensity = 0.5f,
            lightColor = new Color(0.4f, 0.4f, 0.7f),
            fogDensity = 0.03f,
            fogColor = new Color(0.1f, 0.1f, 0.2f)
        },
        TimeOfDay.Storm => new TimeOfDaySettings
        {
            skyColor = new Color(0.08f, 0.08f, 0.12f),
            ambientColor = new Color(0.2f, 0.2f, 0.25f),
            lightIntensity = 0.4f,
            lightColor = new Color(0.5f, 0.5f, 0.6f),
            fogDensity = 0.05f,
            fogColor = new Color(0.15f, 0.15f, 0.2f)
        },
        _ => new TimeOfDaySettings()
    };
}

[System.Serializable]
public struct TimeOfDaySettings
{
    public Color skyColor;
    public Color ambientColor;
    public float lightIntensity;
    public Color lightColor;
    public float fogDensity;
    public Color fogColor;
}
```

#### 6.3 — LevelManager.cs
**Dans `ApplyLevelVisuals()`** (methode ajoutee en section 2) :
```csharp
private void ApplyLevelVisuals()
{
    // ... bar tint (section 2) ...

    // Apply time of day
    ApplyTimeOfDay(currentLevel.timeOfDay);
}

private void ApplyTimeOfDay(TimeOfDay tod)
{
    var settings = EnvironmentData.GetTimeOfDaySettings(tod);

    // Camera background
    if (Camera.main != null)
        Camera.main.backgroundColor = settings.skyColor;

    // Ambient light
    RenderSettings.ambientLight = settings.ambientColor;

    // Directional light (if exists)
    var sun = RenderSettings.sun;
    if (sun != null)
    {
        sun.intensity = settings.lightIntensity;
        sun.color = settings.lightColor;
    }

    // Fog
    RenderSettings.fog = settings.fogDensity > 0f;
    RenderSettings.fogDensity = settings.fogDensity;
    RenderSettings.fogColor = settings.fogColor;
}
```

### Configuration par niveau
| Niveaux | TimeOfDay | Ambiance |
|---------|-----------|----------|
| 1-1 a 1-4 | Morning | Bleu clair, lumiere douce — tutoriel rassurant |
| 1-5 a 1-8 | Afternoon | Orange chaud, ombres — defi qui monte |
| 1-9 a 1-12 | Sunset | Rouge/violet — tension narrative |
| 1-13 a 1-15 | Night | Sombre, neons — pression maximale |
| 1-16 (Boss) | Storm | Eclairs, brouillard — epicque |

---

## 7. MECANIQUES PROGRESSIVES PAR NIVEAU

### Probleme actuel
La fatigue, le djembe et le combo timeout sont soit actifs soit inactifs. Pas de gradation fine par niveau.

### Solution
Ajouter des champs de configuration par niveau pour controler finement chaque mecanique.

### Fichiers a modifier

#### 7.1 — LevelData.cs
**Nouveaux champs** :
```csharp
[Header("Progressive Mechanics")]
[Tooltip("Active le systeme de fatigue pour ce niveau")]
public bool fatigueEnabled = true;

[Tooltip("Active le bouton djembe pour ce niveau")]
public bool djembeEnabled = true;

[Tooltip("Override du combo timeout (0 = valeur par defaut du ComboSystem)")]
[Range(0f, 15f)]
public float comboTimeoutOverride = 0f;

[Tooltip("Multiplicateur de star duration (1 = normal, >1 = etoiles restent plus longtemps)")]
[Range(0.5f, 3f)]
public float starDurationMultiplier = 1f;
```

#### 7.2 — FatigueSystem.cs
Deja partiellement implemente (`ShouldBeEnabled()` verifie les niveaux 1-1 a 1-3). Etendre avec le champ `fatigueEnabled` :

```csharp
private bool ShouldBeEnabled()
{
    if (LevelManager.Instance == null) return true;
    var level = LevelManager.Instance.CurrentLevel;
    if (level == null) return true;

    // Use explicit per-level flag
    return level.fatigueEnabled;
}
```

#### 7.3 — ComboSystem.cs
**Modifier `Update()`** pour utiliser l'override timeout :
```csharp
private void Update()
{
    if (currentCombo > 0)
    {
        float effectiveTimeout = GetEffectiveTimeout();
        if (GrooveSystem.Instance != null)
            effectiveTimeout *= GrooveSystem.Instance.GetComboTimeoutMultiplier();

        if (Time.time - lastStarTime > effectiveTimeout)
        {
            LoseCombo();
        }
    }
}

private float GetEffectiveTimeout()
{
    if (LevelManager.Instance?.CurrentLevel != null
        && LevelManager.Instance.CurrentLevel.comboTimeoutOverride > 0f)
    {
        return LevelManager.Instance.CurrentLevel.comboTimeoutOverride;
    }
    return comboTimeout;
}
```

#### 7.4 — UIManager.cs
**Cacher le panel djembe** si `djembeEnabled == false` :
```csharp
private void HandleLevelLoaded(LevelData level)
{
    // ... existant ...

    if (djembePanel != null)
    {
        djembePanel.SetActive(level.djembeEnabled);
    }
    if (djembeGroup != null)
    {
        djembeGroup.alpha = level.djembeEnabled ? 1f : 0f;
    }
}
```

#### 7.5 — StarController.cs
**Appliquer le `starDurationMultiplier`** :
```csharp
private void ScheduleStarRemoval(BarController bar, float duration)
{
    float multiplier = 1f;
    if (LevelManager.Instance?.CurrentLevel != null)
        multiplier = LevelManager.Instance.CurrentLevel.starDurationMultiplier;

    float effectiveDuration = duration * multiplier / GetSpeedMultiplier();
    // ... lancer le coroutine de removal avec effectiveDuration
}
```

### Tableau de progression
| Niveau | Fatigue | Djembe | ComboTimeout | StarDuration |
|--------|:-------:|:------:|:------------:|:------------:|
| 1-1    | OFF     | OFF    | 10s (genereuse) | 1.5x (longue) |
| 1-2    | OFF     | OFF    | 10s          | 1.5x         |
| 1-3    | OFF     | ON (intro)| 8s       | 1.3x         |
| 1-4    | Gentle  | ON     | 7s           | 1.2x         |
| 1-5    | Gentle  | ON     | 6s           | 1.1x         |
| 1-6    | Gentle  | ON     | 6s           | 1.0x         |
| 1-7    | ON      | ON     | 5s (defaut)  | 1.0x         |
| 1-8    | ON      | ON     | 5s           | 1.0x         |
| 1-9    | ON      | ON     | 5s           | 0.9x         |
| 1-10   | ON      | ON     | 5s           | 0.9x         |
| 1-11   | ON      | ON     | 4.5s         | 0.85x        |
| 1-12   | ON      | ON     | 4.5s         | 0.85x        |
| 1-13   | ON      | ON     | 4s           | 0.8x         |
| 1-14   | ON      | ON     | 4s           | 0.8x         |
| 1-15   | ON      | ON     | 3.5s         | 0.7x         |
| 1-16   | ON      | ON     | 3s           | 0.7x         |

---

## 8. PARTICULES DE FOND PROGRESSIVES

### Probleme actuel
Aucun effet de fond. L'arriere-plan est statique.

### Solution
Un systeme de particules de fond qui evolue avec le niveau et l'intensite du gameplay.

### Nouveau fichier

#### 8.1 — BackgroundParticleController.cs (nouveau)
**Emplacement** : `Scripts/UI/BackgroundParticleController.cs`

```csharp
using UnityEngine;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Manages background ambient particles that intensify with level difficulty.
    /// Levels 1-1 to 1-4: light dust motes
    /// Levels 1-5 to 1-8: floating embers
    /// Levels 1-9 to 1-12: sparks and streaks
    /// Levels 1-13 to 1-15: intense fire/energy particles
    /// Level 1-16 (Storm): rain + lightning flashes
    /// </summary>
    public class BackgroundParticleController : MonoBehaviour
    {
        [Header("Particle Systems")]
        [SerializeField] private ParticleSystem dustParticles;
        [SerializeField] private ParticleSystem emberParticles;
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private ParticleSystem fireParticles;
        [SerializeField] private ParticleSystem rainParticles;

        [Header("Intensity Scaling")]
        [SerializeField] private float baseEmissionRate = 5f;
        [SerializeField] private float maxEmissionRate = 50f;

        private void OnEnable()
        {
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
            GameEvents.OnSpeedMultiplierChanged += HandleSpeedChanged;
            GameEvents.OnGrooveTierChanged += HandleGrooveTierChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
            GameEvents.OnSpeedMultiplierChanged -= HandleSpeedChanged;
            GameEvents.OnGrooveTierChanged -= HandleGrooveTierChanged;
        }

        private void HandleLevelLoaded(LevelData level)
        {
            // Disable all
            StopAll();

            int idx = level.levelIndex;

            if (idx <= 4)
            {
                EnableParticle(dustParticles, baseEmissionRate);
            }
            else if (idx <= 8)
            {
                EnableParticle(dustParticles, baseEmissionRate * 0.5f);
                EnableParticle(emberParticles, baseEmissionRate);
            }
            else if (idx <= 12)
            {
                EnableParticle(emberParticles, baseEmissionRate * 0.5f);
                EnableParticle(sparkParticles, baseEmissionRate * 1.5f);
            }
            else if (idx <= 15)
            {
                EnableParticle(sparkParticles, baseEmissionRate);
                EnableParticle(fireParticles, baseEmissionRate * 2f);
            }
            else // Boss
            {
                EnableParticle(rainParticles, maxEmissionRate);
                EnableParticle(sparkParticles, baseEmissionRate); // Lightning sparks
            }

            // Tint particles with level accent color
            TintParticles(level.accentColor);
        }

        private void HandleSpeedChanged(float speedMultiplier)
        {
            // Scale emission rate with speed — faster = more particles
            float scale = Mathf.Lerp(1f, 2f, (speedMultiplier - 1f) / 1.5f);
            ScaleActiveEmissions(scale);
        }

        private void HandleGrooveTierChanged(int tier)
        {
            // Flow state: burst of particles
            if (tier == 4)
            {
                BurstAllActive(30);
            }
        }

        private void EnableParticle(ParticleSystem ps, float rate)
        {
            if (ps == null) return;
            ps.gameObject.SetActive(true);
            var emission = ps.emission;
            emission.rateOverTime = rate;
            ps.Play();
        }

        private void StopAll()
        {
            StopParticle(dustParticles);
            StopParticle(emberParticles);
            StopParticle(sparkParticles);
            StopParticle(fireParticles);
            StopParticle(rainParticles);
        }

        private void StopParticle(ParticleSystem ps)
        {
            if (ps == null) return;
            ps.Stop();
            ps.gameObject.SetActive(false);
        }

        private void TintParticles(Color color)
        {
            TintParticle(dustParticles, color);
            TintParticle(emberParticles, color);
            TintParticle(sparkParticles, color);
            TintParticle(fireParticles, color);
        }

        private void TintParticle(ParticleSystem ps, Color color)
        {
            if (ps == null || !ps.gameObject.activeSelf) return;
            var main = ps.main;
            main.startColor = new Color(color.r, color.g, color.b, 0.4f);
        }

        private void ScaleActiveEmissions(float scale) { /* scale rateOverTime */ }
        private void BurstAllActive(int count) { /* emit burst on all active */ }
    }
}
```

### Prefab requirement
Creer 5 ParticleSystems en enfants d'un `BackgroundParticles` GO dans le Canvas (render en World Space ou overlay) :
- **Dust** : petits points blancs, mouvement lent ascendant, taille 2-5px, opacite 20%
- **Ember** : points orange, mouvement ascendant + drift, taille 3-8px, opacite 40%
- **Spark** : traits courts, mouvement rapide directionnel, taille 2-12px, opacite 60%
- **Fire** : particules chaudes, mouvement tourbillonnant, taille 5-15px, opacite 50%
- **Rain** : traits verticaux blancs, mouvement descendant rapide, taille 1x20px, opacite 30%

---

## 9. VIGNETTE DYNAMIQUE

### Probleme actuel
L'ecran a le meme cadrage visuel quel que soit le niveau de tension.

### Solution
Une vignette (assombrissement des bords de l'ecran) qui s'intensifie avec la vitesse et la difficulte. Effet subtil mais puissant pour la tension.

### Nouveau fichier

#### 9.1 — VignetteController.cs (nouveau)
**Emplacement** : `Scripts/UI/VignetteController.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;
using MariamJongle.Core;
using MariamJongle.Data;

namespace MariamJongle.UI
{
    /// <summary>
    /// Controls a UI vignette overlay that intensifies with game speed and danger.
    /// Uses a full-screen Image with a radial gradient sprite.
    /// </summary>
    public class VignetteController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image vignetteImage;

        [Header("Intensity")]
        [SerializeField] private float baseIntensity = 0f;       // alpha at 1.0x speed
        [SerializeField] private float maxIntensity = 0.5f;      // alpha at max speed
        [SerializeField] private float dangerIntensity = 0.7f;   // alpha when bar in danger
        [SerializeField] private float smoothSpeed = 3f;

        [Header("Color")]
        [SerializeField] private Color normalVignetteColor = Color.black;
        [SerializeField] private Color dangerVignetteColor = new Color(0.5f, 0f, 0f);
        [SerializeField] private Color burstVignetteColor = new Color(0.8f, 0.2f, 0f);

        private float targetIntensity;
        private Color targetColor;
        private bool isDanger;
        private bool isBurst;

        private void OnEnable()
        {
            GameEvents.OnSpeedMultiplierChanged += HandleSpeedChanged;
            GameEvents.OnBarValueChanged += HandleBarValueChanged;
            GameEvents.OnSpeedBurstStarted += HandleBurstStarted;
            GameEvents.OnSpeedBurstEnded += HandleBurstEnded;
            GameEvents.OnLevelLoaded += HandleLevelLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnSpeedMultiplierChanged -= HandleSpeedChanged;
            GameEvents.OnBarValueChanged -= HandleBarValueChanged;
            GameEvents.OnSpeedBurstStarted -= HandleBurstStarted;
            GameEvents.OnSpeedBurstEnded -= HandleBurstEnded;
            GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        }

        private void Update()
        {
            if (vignetteImage == null) return;

            // Smooth transition
            Color current = vignetteImage.color;
            Color target = targetColor;
            target.a = targetIntensity;

            vignetteImage.color = Color.Lerp(current, target, Time.deltaTime * smoothSpeed);
        }

        private void HandleLevelLoaded(LevelData level)
        {
            // Set base intensity based on level difficulty
            baseIntensity = level.calculatedDifficulty * 0.15f;
            targetIntensity = baseIntensity;
            targetColor = normalVignetteColor;
        }

        private void HandleSpeedChanged(float speed)
        {
            if (!isDanger && !isBurst)
            {
                // Scale vignette with speed: 1.0x = base, 2.0x = maxIntensity
                float t = Mathf.InverseLerp(1f, 2f, speed);
                targetIntensity = Mathf.Lerp(baseIntensity, maxIntensity, t);
                targetColor = normalVignetteColor;
            }
        }

        private void HandleBarValueChanged(string member, float value)
        {
            if (member == "bonus") return;

            if (value <= 20f && value > 0f)
            {
                isDanger = true;
                float dangerT = 1f - (value / 20f);
                targetIntensity = Mathf.Lerp(maxIntensity, dangerIntensity, dangerT);
                targetColor = Color.Lerp(normalVignetteColor, dangerVignetteColor, dangerT);
            }
            else if (isDanger && value > 20f)
            {
                isDanger = false;
            }
        }

        private void HandleBurstStarted()
        {
            isBurst = true;
            targetIntensity = maxIntensity + 0.1f;
            targetColor = burstVignetteColor;
        }

        private void HandleBurstEnded()
        {
            isBurst = false;
        }
    }
}
```

### Prefab requirement
- Creer un sprite `VignetteGradient` : image 256x256, blanc au centre → noir aux bords (radial gradient)
- Placer un `Image` plein ecran dans le Canvas overlay (au-dessus du gameplay, en-dessous du HUD)
- Assigner le sprite, mode `Sliced` ou `Simple`, raycast target = false

---

## 10. ANIMATION D'ENTREE DES MEMBRES

### Probleme actuel
Les blocs membres apparaissent instantanement. Pas de sens d'arrivee ni de choreographie.

### Solution
Les membres actifs entrent un par un avec une animation DOTween (slide-in du bas + scale bounce) en sequence rapide (0.15s entre chaque). Coordonne avec l'intro du quartier (section 3).

### Fichiers a modifier

#### 10.1 — GameButtonUI.cs
**Nouvelle methode** :
```csharp
/// <summary>
/// Plays an entrance animation for this member block.
/// Called by UIManager during level intro sequence.
/// </summary>
/// <param name="delay">Staggered delay for sequential entrance</param>
public void PlayEntranceAnimation(float delay)
{
    if (buttonRect == null) return;

    // Start off-screen (below)
    Vector3 targetScale = normalScale;
    buttonRect.localScale = Vector3.zero;
    buttonRect.anchoredPosition += Vector2.down * 300f;
    Vector2 targetPos = buttonRect.anchoredPosition + Vector2.up * 300f;

    Sequence entrance = DOTween.Sequence();
    entrance.SetDelay(delay);

    // Slide up
    entrance.Append(buttonRect.DOAnchorPos(targetPos, 0.3f).SetEase(Ease.OutCubic));
    // Scale bounce
    entrance.Join(buttonRect.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack, 1.5f));

    // Flash accent color on arrival
    entrance.AppendCallback(() =>
    {
        FlashHit(Color.white, 0.6f, 0.2f);
    });
}
```

#### 10.2 — UIManager.cs (ou LevelIntroUI.cs)
**Orchestrer les entrees** apres l'intro du quartier :
```csharp
private void PlayMemberEntrances()
{
    if (GameManager.Instance == null) return;
    BarController[] bars = GameManager.Instance.Bars;
    if (bars == null) return;

    float delay = 0f;
    float stagger = 0.15f;

    foreach (var bar in bars)
    {
        if (bar == null) continue;
        if (!bar.IsActive) continue; // Skip disabled members

        var button = bar.GetComponent<GameButtonUI>();
        if (button == null) button = bar.GetComponentInChildren<GameButtonUI>();

        if (button != null)
        {
            button.PlayEntranceAnimation(delay);
            delay += stagger;
        }
    }
}
```

Appeler `PlayMemberEntrances()` **dans la sequence d'intro** (section 3), juste avant ou pendant le fadeout du texte du quartier. Timing :
1. Texte du quartier slide-in + fade-in (0-0.3s)
2. Hold (0.3-1.8s) — pendant ce temps, les membres entrent en sequence (a partir de 0.8s)
3. Texte fade-out (1.8-2.3s)
4. `FireLevelIntroComplete()` → le jeu commence

---

## ORDRE D'IMPLEMENTATION RECOMMANDE

### Batch 1 — Fondations (pas de dependances entre eux)
1. **Element 1** : Membres invisibles — rapide, impact immediat
2. **Element 4** : Mode indulgent — change l'experience des premiers niveaux
3. **Element 2** : Palette couleur — champs LevelData + application

### Batch 2 — Gameplay core
4. **Element 5** : SpeedTypes — le plus complexe, le plus impactant
5. **Element 7** : Mecaniques progressives — configure les parametres per-level

### Batch 3 — Visuel narratif
6. **Element 6** : TimeOfDay — ambiance par zone
7. **Element 3** : Intro quartier — necessite le prefab UI

### Batch 4 — Polish
8. **Element 10** : Animation d'entree membres — coordonne avec l'intro
9. **Element 8** : Particules fond — necessite 5 ParticleSystems
10. **Element 9** : Vignette dynamique — necessite sprite gradient

### Estimation
- **Batch 1** : ~200 lignes de code modifie/ajoute
- **Batch 2** : ~350 lignes (SpeedTypeController est le plus gros)
- **Batch 3** : ~250 lignes
- **Batch 4** : ~400 lignes (BackgroundParticleController + VignetteController)
- **Total** : ~1200 lignes de code + mise a jour des 16 .asset

---

## MISE A JOUR DES 16 LEVEL ASSETS

Chaque fichier `Level_1_X_*.asset` doit recevoir les nouveaux champs. Voici le tableau complet :

| Niveau | timeOfDay | barTintColor (R,G,B) | forgiving | fatigueEnabled | djembeEnabled | comboTimeout | starDuration |
|--------|-----------|---------------------|:---------:|:--------------:|:-------------:|:------------:|:------------:|
| 1-1  | Morning  | 0.35, 0.85, 0.45 | true  | false  | false | 10  | 1.5 |
| 1-2  | Morning  | 0.35, 0.85, 0.45 | true  | false  | false | 10  | 1.5 |
| 1-3  | Morning  | 0.35, 0.85, 0.45 | true  | false  | true  | 8   | 1.3 |
| 1-4  | Morning  | 0.30, 0.70, 0.95 | false | true*  | true  | 7   | 1.2 |
| 1-5  | Afternoon| 0.30, 0.70, 0.95 | false | true*  | true  | 6   | 1.1 |
| 1-6  | Afternoon| 0.30, 0.70, 0.95 | false | true*  | true  | 6   | 1.0 |
| 1-7  | Afternoon| 0.70, 0.35, 0.90 | false | true   | true  | 5   | 1.0 |
| 1-8  | Afternoon| 0.70, 0.35, 0.90 | false | true   | true  | 5   | 1.0 |
| 1-9  | Sunset   | 0.70, 0.35, 0.90 | false | true   | true  | 5   | 0.9 |
| 1-10 | Sunset   | 0.70, 0.35, 0.90 | false | true   | true  | 5   | 0.9 |
| 1-11 | Sunset   | 0.95, 0.65, 0.20 | false | true   | true  | 4.5 | 0.85|
| 1-12 | Sunset   | 0.95, 0.65, 0.20 | false | true   | true  | 4.5 | 0.85|
| 1-13 | Night    | 0.95, 0.65, 0.20 | false | true   | true  | 4   | 0.8 |
| 1-14 | Night    | 0.95, 0.25, 0.20 | false | true   | true  | 4   | 0.8 |
| 1-15 | Night    | 0.95, 0.25, 0.20 | false | true   | true  | 3.5 | 0.7 |
| 1-16 | Storm    | 0.95, 0.25, 0.20 | false | true   | true  | 3   | 0.7 |

*`true*` = gentle mode (FatigueSystem applique `gentleThresholdMultiplier = 1.5x`)

---

## NOUVEAUX EVENTS RECAPITULATIF

```csharp
// GameEvents.cs — nouveaux events pour ce plan

// Layout
public static event Action<int> OnMemberLayoutChanged;

// Level Intro
public static event Action OnLevelIntroComplete;

// Forgiving Mode
public static event Action<int> OnScorePenalty;
public static event Action<string> OnForgivingDepletion;

// Speed Burst
public static event Action OnSpeedBurstStarted;
public static event Action OnSpeedBurstEnded;
public static event Action<float> OnSpeedBurstWarning;
```

---

## RISQUES ET MITIGATIONS

| Risque | Impact | Mitigation |
|--------|--------|------------|
| Layout cassé quand membres caches | UI inutilisable | Tester avec 1, 2 et 3 membres. HorizontalLayoutGroup gere automatiquement |
| SpeedType Burst trop punitif | Frustration joueur | Warning visuel 1.5s avant + burst plafonné à 1.8x (pas 2x) |
| Intro trop longue | Impatience au replay | Skip on tap (optionnel). Reduire à 1.5s après premier passage |
| Forgiving mode exploitable | Score farming en laissant mourir | Penalite de score dissuasive (-50 pts minimum) |
| Trop de ParticleSystems | Performance mobile | Pool de 1 ParticleSystem actif maximum par type. Emission rate cappée |
| Vignette trop opaque | Visibilite reduite | maxIntensity plafonnée à 0.5 (50% alpha max) |
| 16 assets à mettre à jour | Erreur manuelle | Script Editor `LevelCreationHelper` pour batch update |
