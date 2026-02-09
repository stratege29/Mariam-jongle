# 🎮 MARIAM JONGLE - Spécifications Techniques Unity 6

> **Document de référence pour Claude Code**
> Version: 1.0
> Dernière mise à jour: Février 2025

---

## 📋 TABLE DES MATIÈRES

1. [Vue d'ensemble du projet](#1-vue-densemble-du-projet)
2. [Concept et Gameplay](#2-concept-et-gameplay)
3. [Architecture technique](#3-architecture-technique)
4. [Structure du projet Unity](#4-structure-du-projet-unity)
5. [Personnage Mariam (3D)](#5-personnage-mariam-3d)
6. [Système de jeu (Game Systems)](#6-système-de-jeu-game-systems)
7. [Interface utilisateur (UI)](#7-interface-utilisateur-ui)
8. [Audio](#8-audio)
9. [Progression et niveaux](#9-progression-et-niveaux)
10. [Monétisation](#10-monétisation)
11. [Scripts C# complets](#11-scripts-c-complets)
12. [Assets requis](#12-assets-requis)
13. [Build et déploiement](#13-build-et-déploiement)

---

## 1. VUE D'ENSEMBLE DU PROJET

### 1.1 Informations générales

| Élément | Détail |
|---------|--------|
| **Nom du jeu** | Mariam Jongle |
| **Genre** | Jeu de rythme / Arcade |
| **Plateformes** | Android, iOS |
| **Moteur** | Unity 6 (6000.x) |
| **Rendu** | URP (Universal Render Pipeline) |
| **Orientation** | Portrait |
| **Résolution cible** | 1080x1920 (9:16) |
| **Target FPS** | 60 FPS |
| **Taille cible APK** | < 100 MB |

### 1.2 Contexte narratif

Le jeu fait partie de l'univers de la BD ivoirienne **"Ultimes Griots"**. Mariam est une jeune griotte qui s'entraîne à jongler avec une balle magique. Le joueur l'aide à maintenir la balle en l'air en tapant sur les boutons au bon moment.

### 1.3 Pitch du jeu

> **"Ne laisse pas tomber la balle !"**
> 
> Un jeu de rythme africain où tu contrôles Mariam qui jongle avec son pied, sa tête et son épaule. Chaque membre a une barre de temps qui descend - tape le bouton avant qu'elle ne se vide ! Attrape les étoiles pour faire des combos et débloquer des récompenses.

---

## 2. CONCEPT ET GAMEPLAY

### 2.1 Règle fondamentale

```
LA BALLE NE DOIT JAMAIS TOUCHER LE SOL
```

### 2.2 Mécaniques de base

#### Les 4 boutons :

| Bouton | Icône | Membre | Vitesse de la barre | Difficulté |
|--------|-------|--------|---------------------|------------|
| **PIED** | 🦶 | Pied droit | Lente (8 sec) | Facile |
| **TÊTE** | 🗣️ | Tête | Moyenne (5 sec) | Medium |
| **ÉPAULE** | 💪 | Épaule droite | Rapide (3 sec) | Difficile |
| **BONUS** | ⭐ | N/A | Variable | Spécial |

#### Système de barres :

```
┌────────────────────────────────────────┐
│  Chaque membre a une barre verticale   │
│  qui se vide progressivement.          │
│                                        │
│  PLEINE ██████████ → VIDE ░░░░░░░░░░  │
│                                        │
│  Si une barre atteint 0 = GAME OVER   │
│                                        │
│  Taper le bouton = Remplit la barre   │
└────────────────────────────────────────┘
```

#### Système d'étoiles et combos :

```
1. Une ÉTOILE (⭐) apparaît aléatoirement sur un bouton
2. Le joueur doit taper ce bouton quand l'étoile est visible
3. Chaque étoile attrapée = +1 COMBO
4. Le combo se réinitialise si le joueur rate une étoile
5. Les paliers de combo donnent des bonus :
   - x5  → Pluie de cauris (monnaie)
   - x10 → Toutes les barres se remplissent
   - x15 → Ralentissement temporaire
   - x20 → Mode Fièvre (points x2)
   - x30 → Mode Griot (invincibilité 10 sec)
```

### 2.3 Difficulté progressive

| Temps écoulé | Multiplicateur de vitesse | Événements |
|--------------|---------------------------|------------|
| 0-30 sec | 1.0x | Apprentissage |
| 30-60 sec | 1.2x | Étoiles plus fréquentes |
| 60-90 sec | 1.5x | 2 étoiles simultanées possibles |
| 90-120 sec | 1.8x | Barres clignotent moins longtemps |
| 120+ sec | 2.0x+ | Chaos total |

### 2.4 Scoring

```csharp
// Points de base par action
TAP_NORMAL = 10 points
TAP_BON (barre < 40%) = 30 points  
TAP_PARFAIT (barre < 20%) = 50 points
TAP_CLUTCH (barre < 10%) = 100 points

// Multiplicateurs
COMBO_MULTIPLIER = 1 + (combo * 0.1)
STAR_BONUS = 100 * combo

// Formule finale
SCORE = BASE_POINTS * COMBO_MULTIPLIER
```

---

## 3. ARCHITECTURE TECHNIQUE

### 3.1 Patterns de conception

```
┌─────────────────────────────────────────────────────────┐
│                    GAME MANAGER                          │
│              (Singleton, DontDestroyOnLoad)             │
├─────────────────────────────────────────────────────────┤
│                         │                                │
│    ┌────────────────────┼────────────────────┐          │
│    │                    │                    │          │
│    ▼                    ▼                    ▼          │
│ ┌──────────┐      ┌──────────┐        ┌──────────┐     │
│ │  STATE   │      │  EVENT   │        │  OBJECT  │     │
│ │ MACHINE  │      │  SYSTEM  │        │  POOLING │     │
│ └──────────┘      └──────────┘        └──────────┘     │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

### 3.2 États du jeu (State Machine)

```
┌─────────┐     ┌─────────┐     ┌─────────┐
│  MENU   │────→│ PLAYING │────→│  PAUSE  │
└─────────┘     └────┬────┘     └─────────┘
                     │                │
                     ▼                │
               ┌──────────┐           │
               │ GAMEOVER │←──────────┘
               └──────────┘
                     │
                     ▼
               ┌──────────┐
               │  RESULT  │
               └──────────┘
```

### 3.3 Event System

```csharp
// Événements du jeu
public static class GameEvents
{
    public static event Action<string> OnButtonPressed;      // "pied", "tete", "epaule", "bonus"
    public static event Action<string> OnBarDepleted;        // Game Over trigger
    public static event Action<int> OnComboChanged;          // Combo UI update
    public static event Action<int> OnScoreChanged;          // Score UI update
    public static event Action<string> OnStarSpawned;        // Étoile apparaît
    public static event Action<string> OnStarCollected;      // Étoile attrapée
    public static event Action<string> OnStarMissed;         // Étoile ratée
    public static event Action OnGameStart;
    public static event Action OnGameOver;
    public static event Action OnGamePause;
    public static event Action OnGameResume;
}
```

---

## 4. STRUCTURE DU PROJET UNITY

### 4.1 Hiérarchie des dossiers

```
Assets/
│
├── _Project/                     # Tout le contenu du jeu
│   │
│   ├── Animations/
│   │   ├── Mariam/
│   │   │   ├── Mariam_Idle.anim
│   │   │   ├── Mariam_HitPied.anim
│   │   │   ├── Mariam_HitTete.anim
│   │   │   ├── Mariam_HitEpaule.anim
│   │   │   ├── Mariam_Fail.anim
│   │   │   └── MariamAnimator.controller
│   │   │
│   │   └── Ball/
│   │       ├── Ball_Bounce.anim
│   │       └── Ball_Squash.anim
│   │
│   ├── Audio/
│   │   ├── Music/
│   │   │   ├── Menu_Theme.mp3
│   │   │   ├── Gameplay_CoupeDecale_90BPM.mp3
│   │   │   ├── Gameplay_CoupeDecale_120BPM.mp3
│   │   │   └── GameOver_Sting.mp3
│   │   │
│   │   └── SFX/
│   │       ├── Hit_Pied.wav
│   │       ├── Hit_Tete.wav
│   │       ├── Hit_Epaule.wav
│   │       ├── Star_Collect.wav
│   │       ├── Combo_5.wav
│   │       ├── Combo_10.wav
│   │       ├── UI_Click.wav
│   │       └── GameOver.wav
│   │
│   ├── Materials/
│   │   ├── Mariam/
│   │   │   ├── M_Mariam_Skin.mat
│   │   │   ├── M_Mariam_Pagne.mat
│   │   │   └── M_Mariam_Hair.mat
│   │   │
│   │   ├── Ball/
│   │   │   ├── M_Ball_Orange.mat
│   │   │   ├── M_Ball_Gold.mat
│   │   │   └── M_Ball_Fire.mat
│   │   │
│   │   └── Environment/
│   │       ├── M_Ground.mat
│   │       └── M_Skybox_Africa.mat
│   │
│   ├── Models/
│   │   ├── Mariam/
│   │   │   └── Mariam.fbx
│   │   │
│   │   ├── Ball/
│   │   │   └── Ball.fbx
│   │   │
│   │   └── Environment/
│   │       ├── Stage_Abidjan.fbx
│   │       ├── Stage_Yamoussoukro.fbx
│   │       └── Props/
│   │
│   ├── Prefabs/
│   │   ├── Characters/
│   │   │   └── Mariam.prefab
│   │   │
│   │   ├── Gameplay/
│   │   │   ├── Ball.prefab
│   │   │   ├── Star.prefab
│   │   │   └── ComboEffect.prefab
│   │   │
│   │   ├── UI/
│   │   │   ├── GameButton.prefab
│   │   │   ├── BarUI.prefab
│   │   │   ├── ScorePopup.prefab
│   │   │   └── ComboPopup.prefab
│   │   │
│   │   └── Effects/
│   │       ├── VFX_Hit.prefab
│   │       ├── VFX_Star.prefab
│   │       └── VFX_Combo.prefab
│   │
│   ├── Scenes/
│   │   ├── _Preload.unity          # Initialisation
│   │   ├── MainMenu.unity
│   │   ├── WorldMap.unity
│   │   ├── Gameplay.unity
│   │   └── Loading.unity
│   │
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs
│   │   │   ├── GameState.cs
│   │   │   ├── GameEvents.cs
│   │   │   ├── Singleton.cs
│   │   │   └── SceneLoader.cs
│   │   │
│   │   ├── Gameplay/
│   │   │   ├── MariamController.cs
│   │   │   ├── BallController.cs
│   │   │   ├── BarController.cs
│   │   │   ├── StarController.cs
│   │   │   ├── ComboSystem.cs
│   │   │   ├── ScoreSystem.cs
│   │   │   └── RhythmSystem.cs
│   │   │
│   │   ├── UI/
│   │   │   ├── UIManager.cs
│   │   │   ├── GameButtonUI.cs
│   │   │   ├── BarUI.cs
│   │   │   ├── ScoreUI.cs
│   │   │   ├── ComboUI.cs
│   │   │   ├── MainMenuUI.cs
│   │   │   ├── GameOverUI.cs
│   │   │   └── WorldMapUI.cs
│   │   │
│   │   ├── Audio/
│   │   │   ├── AudioManager.cs
│   │   │   ├── MusicController.cs
│   │   │   └── SFXController.cs
│   │   │
│   │   ├── Data/
│   │   │   ├── GameData.cs
│   │   │   ├── LevelData.cs
│   │   │   ├── PlayerProgress.cs
│   │   │   └── EquipmentData.cs
│   │   │
│   │   ├── Input/
│   │   │   └── InputManager.cs
│   │   │
│   │   └── Utils/
│   │       ├── ObjectPool.cs
│   │       ├── Extensions.cs
│   │       └── Constants.cs
│   │
│   ├── ScriptableObjects/
│   │   ├── Levels/
│   │   │   ├── Level_1_1.asset
│   │   │   ├── Level_1_2.asset
│   │   │   └── ...
│   │   │
│   │   ├── Equipment/
│   │   │   ├── Balls/
│   │   │   │   ├── Ball_Orange.asset
│   │   │   │   ├── Ball_Coconut.asset
│   │   │   │   └── Ball_Fire.asset
│   │   │   │
│   │   │   ├── Shoes/
│   │   │   │   ├── Shoes_Sandals.asset
│   │   │   │   ├── Shoes_Sneakers.asset
│   │   │   │   └── Shoes_Gold.asset
│   │   │   │
│   │   │   └── Outfits/
│   │   │       ├── Outfit_Classic.asset
│   │   │       └── Outfit_Festival.asset
│   │   │
│   │   └── Audio/
│   │       └── AudioSettings.asset
│   │
│   ├── Textures/
│   │   ├── Characters/
│   │   │   ├── Mariam_Diffuse.png
│   │   │   ├── Mariam_Normal.png
│   │   │   └── Pagne_Wax_Pattern.png
│   │   │
│   │   ├── UI/
│   │   │   ├── Button_Pied.png
│   │   │   ├── Button_Tete.png
│   │   │   ├── Button_Epaule.png
│   │   │   ├── Button_Bonus.png
│   │   │   ├── Bar_Frame.png
│   │   │   ├── Bar_Fill_Green.png
│   │   │   ├── Bar_Fill_Orange.png
│   │   │   ├── Bar_Fill_Red.png
│   │   │   ├── Star.png
│   │   │   └── Icons/
│   │   │
│   │   └── Environment/
│   │       ├── Skybox/
│   │       └── Ground/
│   │
│   └── Shaders/
│       ├── ToonShader.shader
│       └── UIGlow.shader
│
├── Plugins/                      # Packages externes
│   ├── DOTween/
│   └── TextMeshPro/
│
├── Resources/                    # Assets chargés dynamiquement
│   └── ...
│
└── StreamingAssets/              # Fichiers non compressés
    └── ...
```

### 4.2 Scène Gameplay - Hiérarchie

```
Gameplay (Scene)
│
├── --- SYSTEMS ---
│   ├── GameManager
│   ├── AudioManager
│   ├── InputManager
│   └── EventSystem
│
├── --- ENVIRONMENT ---
│   ├── Main Camera
│   ├── Directional Light
│   ├── Stage_Abidjan
│   │   ├── Ground
│   │   ├── Background
│   │   └── Props
│   └── Skybox
│
├── --- GAMEPLAY ---
│   ├── Mariam
│   │   ├── Model
│   │   ├── Animator
│   │   └── HitPoints (empty transforms pour la balle)
│   │       ├── PiedHitPoint
│   │       ├── TeteHitPoint
│   │       └── EpauleHitPoint
│   │
│   ├── Ball
│   │   ├── Model
│   │   ├── Rigidbody
│   │   └── Trail
│   │
│   └── EffectsPool
│       ├── HitEffects
│       └── StarEffects
│
├── --- UI ---
│   ├── Canvas (Screen Space - Overlay)
│   │   ├── Header
│   │   │   ├── ScoreText
│   │   │   ├── ComboText
│   │   │   └── PauseButton
│   │   │
│   │   ├── GameArea
│   │   │   └── ComboEffectContainer
│   │   │
│   │   ├── ControlsArea
│   │   │   ├── BarsContainer
│   │   │   │   ├── Bar_Pied
│   │   │   │   ├── Bar_Tete
│   │   │   │   ├── Bar_Epaule
│   │   │   │   └── Bar_Bonus
│   │   │   │
│   │   │   └── ButtonsContainer
│   │   │       ├── Button_Pied
│   │   │       ├── Button_Tete
│   │   │       ├── Button_Epaule
│   │   │       └── Button_Bonus
│   │   │
│   │   ├── PausePanel (inactive)
│   │   └── GameOverPanel (inactive)
│   │
│   └── SafeArea
│
└── --- AUDIO ---
    ├── MusicSource
    └── SFXSources (pool)
```

---

## 5. PERSONNAGE MARIAM (3D)

### 5.1 Spécifications du modèle

| Paramètre | Valeur |
|-----------|--------|
| **Style** | Low-poly stylisé / Cartoon africain |
| **Polygones** | 3,000 - 5,000 tris max |
| **Rig** | Humanoid (compatible Mixamo) |
| **Taille** | ~1.6 unités Unity (1.6m) |
| **Orientation** | Face à la caméra (légèrement tournée) |

### 5.2 Structure du rig (Skeleton)

```
Armature
├── Hips
│   ├── Spine
│   │   ├── Spine1
│   │   │   ├── Spine2
│   │   │   │   ├── Neck
│   │   │   │   │   └── Head            ← 🗣️ TÊTE (jongle ici)
│   │   │   │   │       ├── LeftEye
│   │   │   │   │       └── RightEye
│   │   │   │   │
│   │   │   │   ├── LeftShoulder
│   │   │   │   │   └── LeftArm
│   │   │   │   │       └── LeftForeArm
│   │   │   │   │           └── LeftHand
│   │   │   │   │
│   │   │   │   └── RightShoulder       ← 💪 ÉPAULE (jongle ici)
│   │   │   │       └── RightArm
│   │   │   │           └── RightForeArm
│   │   │   │               └── RightHand
│   │   │   │
│   ├── LeftUpLeg
│   │   └── LeftLeg
│   │       └── LeftFoot
│   │           └── LeftToeBase
│   │
│   └── RightUpLeg
│       └── RightLeg
│           └── RightFoot               ← 🦶 PIED (jongle ici)
│               └── RightToeBase
```

### 5.3 Points de contact pour la balle (Hit Points)

```csharp
// Positions relatives à Mariam (Transform local)
public class MariamHitPoints : MonoBehaviour
{
    [Header("Hit Points - Positions où la balle rebondit")]
    public Transform piedHitPoint;    // Position: (0.3, 0.2, 0.3)
    public Transform teteHitPoint;    // Position: (0, 1.7, 0.2)
    public Transform epauleHitPoint;  // Position: (0.5, 1.3, 0.1)
}
```

### 5.4 Animations requises

| Animation | Durée | Loop | Description |
|-----------|-------|------|-------------|
| `Mariam_Idle` | 2.0s | ✅ Oui | Respiration, léger balancement |
| `Mariam_HitPied` | 0.4s | ❌ Non | Lève le pied, frappe la balle |
| `Mariam_HitTete` | 0.35s | ❌ Non | Penche la tête, coup de tête |
| `Mariam_HitEpaule` | 0.3s | ❌ Non | Hausse l'épaule, frappe |
| `Mariam_Fail` | 1.0s | ❌ Non | Déception, la balle tombe |
| `Mariam_Celebrate` | 1.5s | ❌ Non | Danse de victoire (combo x10+) |

### 5.5 Animator Controller

```
┌─────────────────────────────────────────────────────────────┐
│                  MARIAM ANIMATOR CONTROLLER                  │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  Parameters:                                                │
│  ├── Trigger: HitPied                                       │
│  ├── Trigger: HitTete                                       │
│  ├── Trigger: HitEpaule                                     │
│  ├── Trigger: Fail                                          │
│  ├── Trigger: Celebrate                                     │
│  └── Bool: IsPlaying                                        │
│                                                             │
│  States:                                                    │
│                                                             │
│            ┌──────────────────────────────────┐             │
│            │                                  │             │
│            │           ┌──────┐               │             │
│            │     ┌────→│ IDLE │←────┐        │             │
│            │     │     └──┬───┘     │        │             │
│            │     │        │         │        │             │
│            │  [done]   [HitPied] [HitTete]   │             │
│            │     │        │         │        │             │
│            │     │        ▼         │        │             │
│            │  ┌──┴────┐          ┌──┴────┐   │             │
│            │  │  HIT  │          │  HIT  │   │             │
│            │  │ PIED  │          │ TETE  │   │             │
│            │  └───────┘          └───────┘   │             │
│            │                                  │             │
│            │  [HitEpaule]                     │             │
│            │     │                            │             │
│            │     ▼                            │             │
│            │  ┌───────┐                       │             │
│            │  │  HIT  │                       │             │
│            │  │EPAULE │                       │             │
│            │  └───────┘                       │             │
│            │                                  │             │
│            └──────────────────────────────────┘             │
│                                                             │
│  Transitions:                                               │
│  - Idle → HitPied: HitPied trigger, duration 0.05s          │
│  - Idle → HitTete: HitTete trigger, duration 0.05s          │
│  - Idle → HitEpaule: HitEpaule trigger, duration 0.05s      │
│  - Hit* → Idle: Exit time 0.9, duration 0.1s                │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 6. SYSTÈME DE JEU (GAME SYSTEMS)

### 6.1 Diagramme des systèmes

```
┌─────────────────────────────────────────────────────────────┐
│                        INPUT MANAGER                         │
│              (Touch / Button Press Detection)                │
└─────────────────────────┬───────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────────┐
│                       GAME MANAGER                           │
│                    (State & Flow Control)                    │
├─────────────────────────────────────────────────────────────┤
│                          │                                   │
│    ┌─────────────────────┼─────────────────────┐            │
│    │                     │                     │            │
│    ▼                     ▼                     ▼            │
│ ┌──────────┐      ┌──────────┐          ┌──────────┐       │
│ │   BAR    │      │  MARIAM  │          │   BALL   │       │
│ │ SYSTEM   │      │CONTROLLER│          │CONTROLLER│       │
│ └────┬─────┘      └────┬─────┘          └────┬─────┘       │
│      │                 │                     │              │
│      │            ┌────┴─────┐               │              │
│      │            │ ANIMATOR │               │              │
│      │            └──────────┘               │              │
│      │                                       │              │
│      └───────────────────┬───────────────────┘              │
│                          │                                   │
│                          ▼                                   │
│                   ┌──────────┐                               │
│                   │  SCORE   │                               │
│                   │  SYSTEM  │                               │
│                   └────┬─────┘                               │
│                        │                                     │
│                        ▼                                     │
│                   ┌──────────┐                               │
│                   │  COMBO   │                               │
│                   │  SYSTEM  │                               │
│                   └────┬─────┘                               │
│                        │                                     │
│                        ▼                                     │
│                   ┌──────────┐                               │
│                   │   STAR   │                               │
│                   │  SYSTEM  │                               │
│                   └──────────┘                               │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### 6.2 Flux de jeu (Game Loop)

```
                    ┌─────────────┐
                    │   START     │
                    └──────┬──────┘
                           │
                           ▼
              ┌────────────────────────┐
              │  Initialize Game State │
              │  - Reset scores        │
              │  - Fill all bars       │
              │  - Start music         │
              └───────────┬────────────┘
                          │
                          ▼
         ┌────────────────────────────────┐
         │         GAME LOOP              │
         │  ┌──────────────────────────┐  │
         │  │   Update Bars (drain)    │  │
         │  └────────────┬─────────────┘  │
         │               │                │
         │               ▼                │
         │  ┌──────────────────────────┐  │
         │  │   Check Bar Empty?       │──┼──→ YES ──→ GAME OVER
         │  └────────────┬─────────────┘  │
         │               │ NO             │
         │               ▼                │
         │  ┌──────────────────────────┐  │
         │  │   Process Input          │  │
         │  │   (Button pressed?)      │  │
         │  └────────────┬─────────────┘  │
         │               │                │
         │               ▼                │
         │  ┌──────────────────────────┐  │
         │  │   Refill Bar             │  │
         │  │   Trigger Animation      │  │
         │  │   Move Ball              │  │
         │  │   Add Score              │  │
         │  └────────────┬─────────────┘  │
         │               │                │
         │               ▼                │
         │  ┌──────────────────────────┐  │
         │  │   Star System Update     │  │
         │  │   - Spawn star?          │  │
         │  │   - Check collection     │  │
         │  │   - Update combo         │  │
         │  └────────────┬─────────────┘  │
         │               │                │
         │               ▼                │
         │  ┌──────────────────────────┐  │
         │  │   Increase Difficulty    │  │
         │  │   (time-based)           │  │
         │  └────────────┬─────────────┘  │
         │               │                │
         │               └───────→ LOOP   │
         └────────────────────────────────┘
```

---

## 7. INTERFACE UTILISATEUR (UI)

### 7.1 Layout de l'écran de jeu

```
┌─────────────────────────────────────────┐
│ ┌─────────────────────────────────────┐ │
│ │  SCORE: 12,450      COMBO: x8 ⭐    │ │  ← HEADER (10%)
│ │                            [⏸]     │ │
│ └─────────────────────────────────────┘ │
│                                         │
│                                         │
│                                         │
│                   🔵                    │
│                                         │
│                  👤                     │  ← GAME AREA (50%)
│                MARIAM                   │
│                                         │
│                                         │
│                                         │
├─────────────────────────────────────────┤
│                                         │
│  ┃████░░┃ ┃██░░░░┃ ┃█░░░░░┃ ┃░░░░░░┃  │  ← BARS (15%)
│                                         │
│  ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐  │
│  │  🦶  │ │  🗣️  │ │  💪  │ │  ⭐  │  │  ← BUTTONS (25%)
│  │ PIED │ │ TÊTE │ │ÉPAULE│ │BONUS │  │
│  └──────┘ └──────┘ └──────┘ └──────┘  │
│                                         │
└─────────────────────────────────────────┘
```

### 7.2 Palette de couleurs

```css
/* Couleurs Côte d'Ivoire + Style africain */

:root {
    /* Primaires */
    --orange-ci: #F77F00;       /* Orange du drapeau */
    --green-ci: #2D6A4F;        /* Vert forêt */
    --white-ci: #FFFFFF;        /* Blanc du drapeau */
    
    /* Secondaires */
    --gold: #FFD60A;            /* Or/Cauris */
    --brown: #5C4033;           /* Terre/Bois */
    --cream: #FFF8E7;           /* Crème/Sable */
    
    /* États */
    --danger-red: #E63946;      /* Barre critique */
    --warning-orange: #FB8500;  /* Barre attention */
    --safe-green: #06D6A0;      /* Barre OK */
    
    /* UI */
    --purple-combo: #7B2CBF;    /* Combo */
    --blue-button: #0077B6;     /* Bouton Tête */
    --dark-bg: #1A1A2E;         /* Fond sombre */
}
```

### 7.3 Boutons - Design

```
┌─────────────────────────────────────────────────────────┐
│                    BUTTON DESIGN                         │
├─────────────────────────────────────────────────────────┤
│                                                         │
│   Normal State:          Pressed State:                 │
│   ┌──────────────┐       ┌──────────────┐              │
│   │ ░░░░░░░░░░░░ │       │ ░░░░░░░░░░░░ │              │
│   │ ░  🦶      ░ │       │ ░  🦶      ░ │              │
│   │ ░  PIED   ░ │  ───→  │ ░  PIED   ░ │              │
│   │ ░░░░░░░░░░░░ │       │ ░░░░░░░░░░░░ │              │
│   └──────────────┘       └──────────────┘              │
│   ████████████████       ████████████████              │
│   (shadow 4px)           (shadow 1px, translateY +3)   │
│                                                         │
│   Couleurs par bouton:                                  │
│   - PIED:   #2D6A4F (vert)                             │
│   - TÊTE:   #0077B6 (bleu)                             │
│   - ÉPAULE: #7B2CBF (violet)                           │
│   - BONUS:  #FFD60A (or)                               │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

### 7.4 Barres - Design

```
┌─────────────────────────────────────────────────────────┐
│                      BAR DESIGN                          │
├─────────────────────────────────────────────────────────┤
│                                                         │
│   Structure:                                            │
│   ┌────────────────┐                                    │
│   │ ████████░░░░░░ │  ← Fill (80%)                     │
│   │ ▓▓▓▓▓▓▓▓░░░░░░ │                                    │
│   │ ████████░░░░░░ │                                    │
│   └────────────────┘  ← Frame (border)                  │
│                                                         │
│   États de couleur:                                     │
│   - 100% - 40%: Vert  (#06D6A0)                        │
│   - 40% - 20%:  Orange (#FB8500) + léger tremblement   │
│   - 20% - 0%:   Rouge (#E63946) + clignotement         │
│                                                         │
│   Avec étoile:                                          │
│   ┌────────────────┐                                    │
│   │ ████ ⭐ ░░░░░░ │  ← Étoile au centre, pulse        │
│   │ ████████░░░░░░ │                                    │
│   │ ████████░░░░░░ │                                    │
│   └────────────────┘                                    │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## 8. AUDIO

### 8.1 Musique

| Piste | BPM | Usage | Durée |
|-------|-----|-------|-------|
| `Menu_Theme.mp3` | 90 | Écran titre | Loop |
| `Gameplay_90BPM.mp3` | 90 | Début de partie | Loop |
| `Gameplay_120BPM.mp3` | 120 | Après 60 sec | Loop |
| `Gameplay_150BPM.mp3` | 150 | Après 120 sec | Loop |
| `GameOver_Sting.mp3` | - | Game Over | 3 sec |
| `Victory_Sting.mp3` | - | Niveau complété | 4 sec |

**Style musical** : Coupé-décalé / Afrobeats ivoirien

### 8.2 Effets sonores (SFX)

| Son | Trigger | Durée | Notes |
|-----|---------|-------|-------|
| `Hit_Pied.wav` | Bouton Pied | 0.15s | Son grave, percussif |
| `Hit_Tete.wav` | Bouton Tête | 0.12s | Son médium, rebond |
| `Hit_Epaule.wav` | Bouton Épaule | 0.1s | Son aigu, rapide |
| `Star_Collect.wav` | Étoile attrapée | 0.2s | Brillant, satisfaisant |
| `Star_Miss.wav` | Étoile ratée | 0.15s | Subtil, décevant |
| `Combo_5.wav` | Combo x5 | 0.3s | Mélodie courte |
| `Combo_10.wav` | Combo x10 | 0.5s | Mélodie + voix |
| `Combo_Break.wav` | Combo perdu | 0.2s | Son descendant |
| `UI_Click.wav` | Bouton UI | 0.1s | Click standard |
| `GameOver.wav` | Game Over | 0.5s | Dramatique |

### 8.3 Voix de Mariam (optionnel)

| Voix | Trigger | Phrase (Nouchi/Français) |
|------|---------|--------------------------|
| `Voice_Clutch.wav` | Tap Clutch | "Ayooo!" / "C'est chaud!" |
| `Voice_Combo5.wav` | Combo x5 | "On est ensemble!" |
| `Voice_Combo10.wav` | Combo x10 | "C'est le feu!" |
| `Voice_GameOver.wav` | Game Over | "Aïe aïe aïe..." |

---

## 9. PROGRESSION ET NIVEAUX

### 9.1 Structure du mode Aventure

```
CÔTE D'IVOIRE (6 mondes au lancement)
│
├── MONDE 1: ABIDJAN (16 niveaux)
│   ├── 1-1: Plateau (Tutoriel)
│   ├── 1-2: Adjamé
│   ├── 1-3: Treichville
│   ├── ...
│   ├── 1-15: Cocody
│   └── 1-16: BOSS - Le Pont HKB
│
├── MONDE 2: YAMOUSSOUKRO (16 niveaux)
│   └── BOSS - La Basilique
│
├── MONDE 3: BOUAKÉ (16 niveaux)
│   └── BOSS - Le Grand Marché
│
├── MONDE 4: KORHOGO (16 niveaux)
│   └── BOSS - Le Masque Sénoufo
│
├── MONDE 5: MAN (16 niveaux)
│   └── BOSS - Les 18 Montagnes
│
└── MONDE 6: SAN PEDRO (16 niveaux)
    └── BOSS - Le Port
```

### 9.2 Types de niveaux

| Type | Objectif | Exemple |
|------|----------|---------|
| **SCORE** | Atteindre X points | "Score: 3,000 pts" |
| **SURVIE** | Tenir X secondes | "Survis 90 secondes" |
| **COMBO** | Attraper X étoiles | "15 étoiles" |
| **MEMBRE** | X jongles avec un membre | "50 jongles PIED" |
| **CONTRAINTE** | Objectif + limitation | "Score 2000, ÉPAULE désactivée" |
| **BOSS** | Survie multi-phases | "Survis 2 minutes, difficulté variable" |

### 9.3 ScriptableObject pour les niveaux

```csharp
[CreateAssetMenu(fileName = "Level", menuName = "MariamJongle/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Identification")]
    public string levelId;           // "1-3"
    public string levelName;         // "Treichville"
    public int worldIndex;           // 1
    public int levelIndex;           // 3
    
    [Header("Objectif")]
    public LevelType levelType;      // Score, Survival, Combo, etc.
    public int targetScore;          // Pour type Score
    public float targetTime;         // Pour type Survival
    public int targetStars;          // Pour type Combo
    public string targetMember;      // Pour type Member ("pied", "tete", "epaule")
    
    [Header("Étoiles (3-star system)")]
    public int star1Threshold;       // Ex: 2000 pts
    public int star2Threshold;       // Ex: 3500 pts
    public int star3Threshold;       // Ex: 5000 pts
    
    [Header("Difficulté")]
    public float initialSpeedMultiplier = 1f;
    public float speedIncreaseRate = 0.01f;    // Par seconde
    public float starSpawnRate = 3f;           // Secondes entre étoiles
    
    [Header("Contraintes")]
    public bool piedEnabled = true;
    public bool teteEnabled = true;
    public bool epauleEnabled = true;
    
    [Header("Visuel")]
    public string stagePrefabName;   // "Stage_Abidjan"
    public string musicTrackName;    // "Gameplay_90BPM"
}

public enum LevelType
{
    Score,
    Survival,
    Combo,
    Member,
    Constraint,
    Boss
}
```

### 9.4 Système d'étoiles et déblocage

```
┌─────────────────────────────────────────────────────────┐
│              SYSTÈME DE PROGRESSION                      │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  Chaque niveau = 3 étoiles possibles                    │
│  Monde = 16 niveaux × 3 = 48 étoiles max               │
│                                                         │
│  Déblocage des mondes:                                  │
│  ├── Monde 2: 20 étoiles (sur 48 du Monde 1)           │
│  ├── Monde 3: 50 étoiles totales                       │
│  ├── Monde 4: 90 étoiles totales                       │
│  ├── Monde 5: 140 étoiles totales                      │
│  └── Monde 6: 200 étoiles totales                      │
│                                                         │
│  Coffres bonus par monde:                               │
│  ├── 15 étoiles → Coffre Bronze (100 cauris)           │
│  ├── 30 étoiles → Coffre Argent (chaussure rare)       │
│  ├── 45 étoiles → Coffre Or (balle rare)               │
│  └── 48 étoiles → Coffre Légendaire (tenue)            │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## 10. MONÉTISATION

### 10.1 Économie du jeu

**Monnaie principale** : Cauris (🐚)

| Source | Cauris gagnés |
|--------|---------------|
| Partie complète | 10-50 |
| Étoile de niveau | 20 par étoile |
| Combo x10+ | 10-100 |
| Défi quotidien | 30-100 |
| Pub regardée | 50 |
| Coffre monde | 100-500 |

### 10.2 Système de vies

```
❤️❤️❤️❤️❤️  5 vies maximum

Game Over = -1 vie

Récupération:
├── +1 vie toutes les 20 minutes (gratuit)
├── +1 vie en regardant une pub
├── +1 vie demandée à un ami
└── +5 vies = 100 cauris OU 0.99€

Exception: Les 10 premiers niveaux = vies infinies
```

### 10.3 Boutique

| Item | Prix (Cauris) | Prix (€) |
|------|---------------|----------|
| 5 vies | 100 | 0.99 |
| Balle rare | 500 | - |
| Chaussure rare | 800 | - |
| Tenue rare | 1000 | - |
| Pack 1000 cauris | - | 4.99 |
| Pack 5000 cauris | - | 19.99 |
| No Ads (permanent) | - | 4.99 |

### 10.4 Publicités

| Type | Quand | Récompense |
|------|-------|------------|
| Rewarded Video | Bouton "Regarder pub" | +1 vie OU +50 cauris |
| Interstitial | Toutes les 3 parties | - |
| Banner | Écran résultat | - |

---

## 11. SCRIPTS C# COMPLETS

### 11.1 GameManager.cs

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace MariamJongle.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.Menu;
        
        [Header("References")]
        [SerializeField] private MariamController mariam;
        [SerializeField] private BallController ball;
        [SerializeField] private BarController[] bars;
        [SerializeField] private StarController starController;
        [SerializeField] private ScoreSystem scoreSystem;
        [SerializeField] private ComboSystem comboSystem;
        
        [Header("Game Settings")]
        [SerializeField] private float baseSpeedMultiplier = 1f;
        [SerializeField] private float speedIncreaseRate = 0.01f;
        
        // Events
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnGameStart;
        public static event Action OnGameOver;
        public static event Action OnGamePause;
        public static event Action OnGameResume;
        
        // Runtime
        private float gameTime;
        private float currentSpeedMultiplier;
        
        public GameState CurrentState => currentState;
        public float CurrentSpeedMultiplier => currentSpeedMultiplier;
        public float GameTime => gameTime;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        private void Start()
        {
            SetState(GameState.Menu);
        }
        
        private void Update()
        {
            if (currentState != GameState.Playing) return;
            
            // Update game time
            gameTime += Time.deltaTime;
            
            // Increase difficulty over time
            currentSpeedMultiplier = baseSpeedMultiplier + (gameTime * speedIncreaseRate);
        }
        
        public void SetState(GameState newState)
        {
            currentState = newState;
            OnGameStateChanged?.Invoke(newState);
            
            switch (newState)
            {
                case GameState.Menu:
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Paused:
                    Time.timeScale = 0f;
                    OnGamePause?.Invoke();
                    break;
                    
                case GameState.GameOver:
                    Time.timeScale = 1f;
                    OnGameOver?.Invoke();
                    SaveHighScore();
                    break;
            }
        }
        
        public void StartGame()
        {
            // Reset everything
            gameTime = 0f;
            currentSpeedMultiplier = baseSpeedMultiplier;
            
            scoreSystem.Reset();
            comboSystem.Reset();
            
            foreach (var bar in bars)
            {
                bar.Reset();
            }
            
            ball.Reset();
            mariam.Reset();
            starController.Reset();
            
            SetState(GameState.Playing);
            OnGameStart?.Invoke();
        }
        
        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
        }
        
        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetState(GameState.Playing);
                OnGameResume?.Invoke();
            }
        }
        
        public void TriggerGameOver()
        {
            if (currentState == GameState.Playing)
            {
                mariam.PlayFailAnimation();
                ball.Fall();
                SetState(GameState.GameOver);
            }
        }
        
        public void RestartGame()
        {
            StartGame();
        }
        
        public void GoToMainMenu()
        {
            SetState(GameState.Menu);
            SceneManager.LoadScene("MainMenu");
        }
        
        private void SaveHighScore()
        {
            int currentScore = scoreSystem.CurrentScore;
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            
            if (currentScore > highScore)
            {
                PlayerPrefs.SetInt("HighScore", currentScore);
                PlayerPrefs.Save();
            }
        }
        
        public int GetHighScore()
        {
            return PlayerPrefs.GetInt("HighScore", 0);
        }
    }
    
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver,
        Result
    }
}
```

### 11.2 MariamController.cs

```csharp
using UnityEngine;
using System;

namespace MariamJongle.Gameplay
{
    public class MariamController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Animator animator;
        
        [Header("Hit Points")]
        [SerializeField] private Transform piedHitPoint;
        [SerializeField] private Transform teteHitPoint;
        [SerializeField] private Transform epauleHitPoint;
        
        // Animator parameter hashes
        private static readonly int HitPiedTrigger = Animator.StringToHash("HitPied");
        private static readonly int HitTeteTrigger = Animator.StringToHash("HitTete");
        private static readonly int HitEpauleTrigger = Animator.StringToHash("HitEpaule");
        private static readonly int FailTrigger = Animator.StringToHash("Fail");
        private static readonly int CelebrateTrigger = Animator.StringToHash("Celebrate");
        private static readonly int IsPlayingBool = Animator.StringToHash("IsPlaying");
        
        // Events
        public static event Action<string, Transform> OnMemberHit;
        
        public Transform PiedHitPoint => piedHitPoint;
        public Transform TeteHitPoint => teteHitPoint;
        public Transform EpauleHitPoint => epauleHitPoint;
        
        private void OnEnable()
        {
            InputManager.OnButtonPressed += HandleButtonPressed;
        }
        
        private void OnDisable()
        {
            InputManager.OnButtonPressed -= HandleButtonPressed;
        }
        
        public void Reset()
        {
            animator.SetBool(IsPlayingBool, true);
            animator.ResetTrigger(FailTrigger);
        }
        
        private void HandleButtonPressed(string member)
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            switch (member)
            {
                case "pied":
                    PlayHitPied();
                    break;
                case "tete":
                    PlayHitTete();
                    break;
                case "epaule":
                    PlayHitEpaule();
                    break;
            }
        }
        
        public void PlayHitPied()
        {
            animator.SetTrigger(HitPiedTrigger);
            OnMemberHit?.Invoke("pied", piedHitPoint);
        }
        
        public void PlayHitTete()
        {
            animator.SetTrigger(HitTeteTrigger);
            OnMemberHit?.Invoke("tete", teteHitPoint);
        }
        
        public void PlayHitEpaule()
        {
            animator.SetTrigger(HitEpauleTrigger);
            OnMemberHit?.Invoke("epaule", epauleHitPoint);
        }
        
        public void PlayFailAnimation()
        {
            animator.SetBool(IsPlayingBool, false);
            animator.SetTrigger(FailTrigger);
        }
        
        public void PlayCelebrateAnimation()
        {
            animator.SetTrigger(CelebrateTrigger);
        }
        
        public Transform GetHitPoint(string member)
        {
            return member switch
            {
                "pied" => piedHitPoint,
                "tete" => teteHitPoint,
                "epaule" => epauleHitPoint,
                _ => transform
            };
        }
    }
}
```

### 11.3 BallController.cs

```csharp
using UnityEngine;
using System.Collections;

namespace MariamJongle.Gameplay
{
    public class BallController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private TrailRenderer trail;
        
        [Header("Physics")]
        [SerializeField] private float bounceForce = 8f;
        [SerializeField] private float gravity = 15f;
        [SerializeField] private float horizontalDamping = 0.95f;
        
        [Header("Squash & Stretch")]
        [SerializeField] private float squashAmount = 0.7f;
        [SerializeField] private float stretchAmount = 1.3f;
        [SerializeField] private float squashDuration = 0.1f;
        
        [Header("References")]
        [SerializeField] private MariamController mariam;
        
        private Vector3 originalScale;
        private Vector3 velocity;
        private bool isActive;
        
        private void Awake()
        {
            originalScale = transform.localScale;
        }
        
        private void OnEnable()
        {
            MariamController.OnMemberHit += HandleMemberHit;
        }
        
        private void OnDisable()
        {
            MariamController.OnMemberHit -= HandleMemberHit;
        }
        
        private void Update()
        {
            if (!isActive) return;
            
            // Apply gravity
            velocity.y -= gravity * Time.deltaTime;
            
            // Apply horizontal damping
            velocity.x *= horizontalDamping;
            velocity.z *= horizontalDamping;
            
            // Move ball
            transform.position += velocity * Time.deltaTime;
            
            // Rotate ball based on movement
            transform.Rotate(velocity.x * 50f * Time.deltaTime, 0f, -velocity.z * 50f * Time.deltaTime);
        }
        
        public void Reset()
        {
            isActive = true;
            transform.localScale = originalScale;
            
            // Position ball above Mariam's head
            Vector3 startPos = mariam.TeteHitPoint.position + Vector3.up * 0.5f;
            transform.position = startPos;
            
            velocity = Vector3.zero;
            
            if (trail != null)
            {
                trail.Clear();
                trail.enabled = true;
            }
        }
        
        private void HandleMemberHit(string member, Transform hitPoint)
        {
            if (!isActive) return;
            
            // Calculate bounce direction
            Vector3 direction = GetBounceDirection(member);
            
            // Apply bounce
            velocity = direction * bounceForce;
            
            // Move ball to hit point
            transform.position = hitPoint.position;
            
            // Squash and stretch effect
            StartCoroutine(SquashAndStretch());
            
            // Play hit effect
            PlayHitEffect(hitPoint.position);
        }
        
        private Vector3 GetBounceDirection(string member)
        {
            return member switch
            {
                "pied" => new Vector3(
                    Random.Range(-0.2f, 0.2f),
                    1f,
                    Random.Range(-0.1f, 0.1f)
                ).normalized,
                
                "tete" => new Vector3(
                    Random.Range(-0.1f, 0.1f),
                    1f,
                    -0.2f
                ).normalized,
                
                "epaule" => new Vector3(
                    Random.Range(0.3f, 0.5f),
                    1f,
                    Random.Range(-0.1f, 0.1f)
                ).normalized,
                
                _ => Vector3.up
            };
        }
        
        private IEnumerator SquashAndStretch()
        {
            // Squash
            Vector3 squashScale = new Vector3(
                originalScale.x * (1f / squashAmount),
                originalScale.y * squashAmount,
                originalScale.z * (1f / squashAmount)
            );
            
            transform.localScale = squashScale;
            
            yield return new WaitForSeconds(squashDuration);
            
            // Stretch
            Vector3 stretchScale = new Vector3(
                originalScale.x * (1f / stretchAmount),
                originalScale.y * stretchAmount,
                originalScale.z * (1f / stretchAmount)
            );
            
            transform.localScale = stretchScale;
            
            yield return new WaitForSeconds(squashDuration);
            
            // Return to normal
            transform.localScale = originalScale;
        }
        
        private void PlayHitEffect(Vector3 position)
        {
            // Spawn VFX from pool
            // EffectsPool.Instance.SpawnHitEffect(position);
        }
        
        public void Fall()
        {
            isActive = false;
            
            // Let ball fall with physics
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.velocity = velocity;
            }
            
            if (trail != null)
            {
                trail.enabled = false;
            }
        }
    }
}
```

### 11.4 BarController.cs

```csharp
using UnityEngine;
using UnityEngine.UI;
using System;

namespace MariamJongle.Gameplay
{
    public class BarController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string memberName;  // "pied", "tete", "epaule", "bonus"
        [SerializeField] private float drainRate = 12f;  // % per second
        
        [Header("UI References")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Image frameImage;
        [SerializeField] private GameObject starIndicator;
        
        [Header("Colors")]
        [SerializeField] private Color safeColor = new Color(0.02f, 0.84f, 0.63f);    // #06D6A0
        [SerializeField] private Color warningColor = new Color(0.98f, 0.52f, 0f);    // #FB8500
        [SerializeField] private Color dangerColor = new Color(0.9f, 0.22f, 0.27f);   // #E63946
        
        [Header("Thresholds")]
        [SerializeField] private float warningThreshold = 40f;
        [SerializeField] private float dangerThreshold = 20f;
        
        // Events
        public static event Action<string> OnBarDepleted;
        public static event Action<string, float> OnBarValueChanged;
        
        // Runtime
        private float currentValue = 100f;
        private bool hasStar;
        private bool isActive = true;
        
        public string MemberName => memberName;
        public float CurrentValue => currentValue;
        public bool HasStar => hasStar;
        
        private void OnEnable()
        {
            InputManager.OnButtonPressed += HandleButtonPressed;
        }
        
        private void OnDisable()
        {
            InputManager.OnButtonPressed -= HandleButtonPressed;
        }
        
        private void Update()
        {
            if (!isActive) return;
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            if (memberName == "bonus" && !hasStar) return;  // Bonus bar only drains with star
            
            // Drain bar
            float drainAmount = drainRate * GameManager.Instance.CurrentSpeedMultiplier * Time.deltaTime;
            SetValue(currentValue - drainAmount);
            
            // Check for game over
            if (currentValue <= 0f && memberName != "bonus")
            {
                OnBarDepleted?.Invoke(memberName);
                GameManager.Instance.TriggerGameOver();
            }
        }
        
        public void Reset()
        {
            isActive = true;
            SetValue(memberName == "bonus" ? 0f : 100f);
            RemoveStar();
        }
        
        private void HandleButtonPressed(string member)
        {
            if (member != memberName) return;
            if (!isActive) return;
            
            // Refill bar (except bonus)
            if (memberName != "bonus")
            {
                Refill();
            }
            
            // Check for star collection
            if (hasStar)
            {
                CollectStar();
            }
        }
        
        public void Refill()
        {
            SetValue(100f);
            
            // Play refill effect
            // ...
        }
        
        public void SetValue(float value)
        {
            currentValue = Mathf.Clamp(value, 0f, 100f);
            
            // Update fill
            if (fillImage != null)
            {
                fillImage.fillAmount = currentValue / 100f;
                fillImage.color = GetBarColor();
            }
            
            OnBarValueChanged?.Invoke(memberName, currentValue);
        }
        
        private Color GetBarColor()
        {
            if (currentValue <= dangerThreshold)
                return dangerColor;
            if (currentValue <= warningThreshold)
                return warningColor;
            return safeColor;
        }
        
        public void ShowStar()
        {
            hasStar = true;
            if (starIndicator != null)
            {
                starIndicator.SetActive(true);
            }
            
            // For bonus bar, fill it when star appears
            if (memberName == "bonus")
            {
                SetValue(100f);
            }
        }
        
        public void RemoveStar()
        {
            hasStar = false;
            if (starIndicator != null)
            {
                starIndicator.SetActive(false);
            }
            
            // For bonus bar, empty it when star is removed
            if (memberName == "bonus")
            {
                SetValue(0f);
            }
        }
        
        private void CollectStar()
        {
            RemoveStar();
            ComboSystem.Instance.AddCombo();
            ScoreSystem.Instance.AddStarBonus();
            AudioManager.Instance.PlaySFX("Star_Collect");
        }
    }
}
```

### 11.5 InputManager.cs

```csharp
using UnityEngine;
using System;

namespace MariamJongle.Core
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }
        
        // Events
        public static event Action<string> OnButtonPressed;
        
        // Keyboard mapping
        private KeyCode piedKey = KeyCode.A;
        private KeyCode teteKey = KeyCode.S;
        private KeyCode epauleKey = KeyCode.D;
        private KeyCode bonusKey = KeyCode.Space;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            // Keyboard input (for testing)
            if (Input.GetKeyDown(piedKey))
                TriggerButton("pied");
            if (Input.GetKeyDown(teteKey))
                TriggerButton("tete");
            if (Input.GetKeyDown(epauleKey))
                TriggerButton("epaule");
            if (Input.GetKeyDown(bonusKey))
                TriggerButton("bonus");
        }
        
        // Called by UI buttons
        public void OnPiedButtonPressed() => TriggerButton("pied");
        public void OnTeteButtonPressed() => TriggerButton("tete");
        public void OnEpauleButtonPressed() => TriggerButton("epaule");
        public void OnBonusButtonPressed() => TriggerButton("bonus");
        
        private void TriggerButton(string member)
        {
            OnButtonPressed?.Invoke(member);
            
            // Haptic feedback on mobile
            #if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
            #endif
        }
    }
}
```

### 11.6 ScoreSystem.cs

```csharp
using UnityEngine;
using System;

namespace MariamJongle.Gameplay
{
    public class ScoreSystem : MonoBehaviour
    {
        public static ScoreSystem Instance { get; private set; }
        
        [Header("Score Values")]
        [SerializeField] private int basePoints = 10;
        [SerializeField] private int goodPoints = 30;
        [SerializeField] private int perfectPoints = 50;
        [SerializeField] private int clutchPoints = 100;
        [SerializeField] private int starBaseBonus = 100;
        
        [Header("Thresholds")]
        [SerializeField] private float goodThreshold = 40f;
        [SerializeField] private float perfectThreshold = 20f;
        [SerializeField] private float clutchThreshold = 10f;
        
        // Events
        public static event Action<int> OnScoreChanged;
        public static event Action<int, string> OnScorePopup;  // Points, Type
        
        private int currentScore;
        
        public int CurrentScore => currentScore;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        private void OnEnable()
        {
            InputManager.OnButtonPressed += HandleButtonPressed;
        }
        
        private void OnDisable()
        {
            InputManager.OnButtonPressed -= HandleButtonPressed;
        }
        
        public void Reset()
        {
            currentScore = 0;
            OnScoreChanged?.Invoke(currentScore);
        }
        
        private void HandleButtonPressed(string member)
        {
            if (member == "bonus") return;  // Bonus doesn't give regular points
            
            // Get the bar value to determine timing bonus
            BarController bar = FindBarByMember(member);
            if (bar == null) return;
            
            float barValue = bar.CurrentValue;
            
            // Calculate points based on timing
            int points;
            string timing;
            
            if (barValue <= clutchThreshold)
            {
                points = clutchPoints;
                timing = "CLUTCH!";
            }
            else if (barValue <= perfectThreshold)
            {
                points = perfectPoints;
                timing = "PARFAIT!";
            }
            else if (barValue <= goodThreshold)
            {
                points = goodPoints;
                timing = "BON";
            }
            else
            {
                points = basePoints;
                timing = "";
            }
            
            // Apply combo multiplier
            float comboMultiplier = 1f + (ComboSystem.Instance.CurrentCombo * 0.1f);
            points = Mathf.RoundToInt(points * comboMultiplier);
            
            AddScore(points, timing);
        }
        
        public void AddScore(int points, string type = "")
        {
            currentScore += points;
            OnScoreChanged?.Invoke(currentScore);
            
            if (!string.IsNullOrEmpty(type))
            {
                OnScorePopup?.Invoke(points, type);
            }
        }
        
        public void AddStarBonus()
        {
            int combo = ComboSystem.Instance.CurrentCombo;
            int bonus = starBaseBonus * combo;
            AddScore(bonus, $"x{combo}!");
        }
        
        private BarController FindBarByMember(string member)
        {
            BarController[] bars = FindObjectsOfType<BarController>();
            foreach (var bar in bars)
            {
                if (bar.MemberName == member)
                    return bar;
            }
            return null;
        }
    }
}
```

### 11.7 ComboSystem.cs

```csharp
using UnityEngine;
using System;

namespace MariamJongle.Gameplay
{
    public class ComboSystem : MonoBehaviour
    {
        public static ComboSystem Instance { get; private set; }
        
        [Header("Combo Rewards")]
        [SerializeField] private int comboThreshold1 = 5;   // Cauris
        [SerializeField] private int comboThreshold2 = 10;  // Refill bars
        [SerializeField] private int comboThreshold3 = 15;  // Slow down
        [SerializeField] private int comboThreshold4 = 20;  // Fever mode
        [SerializeField] private int comboThreshold5 = 30;  // Griot mode
        
        // Events
        public static event Action<int> OnComboChanged;
        public static event Action<int> OnComboMilestone;  // Threshold reached
        public static event Action OnComboLost;
        
        private int currentCombo;
        private int maxCombo;
        private float lastStarTime;
        private float comboTimeout = 5f;
        
        public int CurrentCombo => currentCombo;
        public int MaxCombo => maxCombo;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        private void Update()
        {
            // Check for combo timeout
            if (currentCombo > 0 && Time.time - lastStarTime > comboTimeout)
            {
                LoseCombo();
            }
        }
        
        public void Reset()
        {
            currentCombo = 0;
            maxCombo = 0;
            lastStarTime = Time.time;
            OnComboChanged?.Invoke(currentCombo);
        }
        
        public void AddCombo()
        {
            currentCombo++;
            lastStarTime = Time.time;
            
            if (currentCombo > maxCombo)
            {
                maxCombo = currentCombo;
            }
            
            OnComboChanged?.Invoke(currentCombo);
            
            // Check milestones
            CheckMilestones();
        }
        
        public void LoseCombo()
        {
            if (currentCombo > 0)
            {
                currentCombo = 0;
                OnComboChanged?.Invoke(currentCombo);
                OnComboLost?.Invoke();
            }
        }
        
        private void CheckMilestones()
        {
            if (currentCombo == comboThreshold1)
            {
                // Reward: Cauris
                OnComboMilestone?.Invoke(comboThreshold1);
                AudioManager.Instance.PlaySFX("Combo_5");
            }
            else if (currentCombo == comboThreshold2)
            {
                // Reward: Refill all bars
                OnComboMilestone?.Invoke(comboThreshold2);
                RefillAllBars();
                AudioManager.Instance.PlaySFX("Combo_10");
            }
            else if (currentCombo == comboThreshold3)
            {
                // Reward: Slow down
                OnComboMilestone?.Invoke(comboThreshold3);
                StartSlowdown();
            }
            else if (currentCombo == comboThreshold4)
            {
                // Reward: Fever mode (x2 points)
                OnComboMilestone?.Invoke(comboThreshold4);
                StartFeverMode();
            }
            else if (currentCombo == comboThreshold5)
            {
                // Reward: Griot mode (invincibility)
                OnComboMilestone?.Invoke(comboThreshold5);
                StartGriotMode();
            }
        }
        
        private void RefillAllBars()
        {
            BarController[] bars = FindObjectsOfType<BarController>();
            foreach (var bar in bars)
            {
                if (bar.MemberName != "bonus")
                {
                    bar.Refill();
                }
            }
        }
        
        private void StartSlowdown()
        {
            // Temporarily reduce speed multiplier
            StartCoroutine(SlowdownCoroutine());
        }
        
        private System.Collections.IEnumerator SlowdownCoroutine()
        {
            // Implementation
            yield return new WaitForSeconds(5f);
        }
        
        private void StartFeverMode()
        {
            // Double points for X seconds
            StartCoroutine(FeverModeCoroutine());
        }
        
        private System.Collections.IEnumerator FeverModeCoroutine()
        {
            // Implementation
            yield return new WaitForSeconds(10f);
        }
        
        private void StartGriotMode()
        {
            // Invincibility for X seconds
            StartCoroutine(GriotModeCoroutine());
        }
        
        private System.Collections.IEnumerator GriotModeCoroutine()
        {
            // Implementation
            yield return new WaitForSeconds(10f);
        }
    }
}
```

### 11.8 StarController.cs

```csharp
using UnityEngine;
using System.Collections;

namespace MariamJongle.Gameplay
{
    public class StarController : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float baseSpawnInterval = 3f;
        [SerializeField] private float minSpawnInterval = 1f;
        [SerializeField] private float starDuration = 4f;
        
        [Header("References")]
        [SerializeField] private BarController[] bars;
        
        private Coroutine spawnCoroutine;
        
        private void OnEnable()
        {
            GameManager.OnGameStart += StartSpawning;
            GameManager.OnGameOver += StopSpawning;
        }
        
        private void OnDisable()
        {
            GameManager.OnGameStart -= StartSpawning;
            GameManager.OnGameOver -= StopSpawning;
        }
        
        public void Reset()
        {
            StopSpawning();
            
            // Remove all stars
            foreach (var bar in bars)
            {
                bar.RemoveStar();
            }
        }
        
        private void StartSpawning()
        {
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }
        
        private void StopSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        }
        
        private IEnumerator SpawnLoop()
        {
            // Initial delay
            yield return new WaitForSeconds(2f);
            
            while (true)
            {
                SpawnStar();
                
                // Calculate next spawn time based on difficulty
                float interval = baseSpawnInterval / GameManager.Instance.CurrentSpeedMultiplier;
                interval = Mathf.Max(interval, minSpawnInterval);
                
                // Add some randomness
                interval += Random.Range(-0.5f, 1f);
                
                yield return new WaitForSeconds(interval);
            }
        }
        
        private void SpawnStar()
        {
            // Find available bars (without stars)
            var availableBars = new System.Collections.Generic.List<BarController>();
            
            foreach (var bar in bars)
            {
                if (!bar.HasStar)
                {
                    availableBars.Add(bar);
                }
            }
            
            if (availableBars.Count == 0) return;
            
            // Pick random bar
            int index = Random.Range(0, availableBars.Count);
            BarController selectedBar = availableBars[index];
            
            // Show star
            selectedBar.ShowStar();
            
            // Schedule star removal
            StartCoroutine(RemoveStarAfterDelay(selectedBar));
        }
        
        private IEnumerator RemoveStarAfterDelay(BarController bar)
        {
            float duration = starDuration / GameManager.Instance.CurrentSpeedMultiplier;
            yield return new WaitForSeconds(duration);
            
            if (bar.HasStar)
            {
                bar.RemoveStar();
                ComboSystem.Instance.LoseCombo();
            }
        }
    }
}
```

### 11.9 AudioManager.cs

```csharp
using UnityEngine;
using System.Collections.Generic;

namespace MariamJongle.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        
        [Header("Music Tracks")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameplayMusic90;
        [SerializeField] private AudioClip gameplayMusic120;
        [SerializeField] private AudioClip gameplayMusic150;
        
        [Header("SFX")]
        [SerializeField] private AudioClip hitPied;
        [SerializeField] private AudioClip hitTete;
        [SerializeField] private AudioClip hitEpaule;
        [SerializeField] private AudioClip starCollect;
        [SerializeField] private AudioClip combo5;
        [SerializeField] private AudioClip combo10;
        [SerializeField] private AudioClip gameOver;
        [SerializeField] private AudioClip uiClick;
        
        private Dictionary<string, AudioClip> sfxDictionary;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeSFXDictionary();
        }
        
        private void InitializeSFXDictionary()
        {
            sfxDictionary = new Dictionary<string, AudioClip>
            {
                { "Hit_Pied", hitPied },
                { "Hit_Tete", hitTete },
                { "Hit_Epaule", hitEpaule },
                { "Star_Collect", starCollect },
                { "Combo_5", combo5 },
                { "Combo_10", combo10 },
                { "GameOver", gameOver },
                { "UI_Click", uiClick }
            };
        }
        
        private void OnEnable()
        {
            InputManager.OnButtonPressed += HandleButtonPressed;
            GameManager.OnGameStateChanged += HandleGameStateChanged;
        }
        
        private void OnDisable()
        {
            InputManager.OnButtonPressed -= HandleButtonPressed;
            GameManager.OnGameStateChanged -= HandleGameStateChanged;
        }
        
        private void HandleButtonPressed(string member)
        {
            string sfxName = member switch
            {
                "pied" => "Hit_Pied",
                "tete" => "Hit_Tete",
                "epaule" => "Hit_Epaule",
                _ => null
            };
            
            if (sfxName != null)
            {
                PlaySFX(sfxName);
            }
        }
        
        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Menu:
                    PlayMusic(menuMusic);
                    break;
                case GameState.Playing:
                    PlayMusic(gameplayMusic90);
                    break;
                case GameState.GameOver:
                    StopMusic();
                    PlaySFX("GameOver");
                    break;
            }
        }
        
        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
        
        public void StopMusic()
        {
            musicSource.Stop();
        }
        
        public void PlaySFX(string name)
        {
            if (sfxDictionary.TryGetValue(name, out AudioClip clip))
            {
                sfxSource.PlayOneShot(clip);
            }
        }
        
        public void PlaySFX(AudioClip clip)
        {
            sfxSource.PlayOneShot(clip);
        }
        
        // Upgrade music based on game time
        public void CheckMusicUpgrade(float gameTime)
        {
            if (gameTime > 120f && musicSource.clip != gameplayMusic150)
            {
                PlayMusic(gameplayMusic150);
            }
            else if (gameTime > 60f && musicSource.clip != gameplayMusic120)
            {
                PlayMusic(gameplayMusic120);
            }
        }
    }
}
```

---

## 12. ASSETS REQUIS

### 12.1 Modèles 3D

| Asset | Format | Polygones | Notes |
|-------|--------|-----------|-------|
| Mariam.fbx | FBX | 3-5K tris | Rigged, humanoid |
| Ball.fbx | FBX | 500 tris | Simple sphere |
| Stage_Abidjan.fbx | FBX | 10K tris | Low-poly buildings |

### 12.2 Textures

| Texture | Résolution | Format |
|---------|------------|--------|
| Mariam_Diffuse | 1024x1024 | PNG |
| Mariam_Normal | 1024x1024 | PNG |
| Pagne_Wax | 512x512 | PNG (tileable) |
| Ball_* | 256x256 | PNG |
| UI_* | Variable | PNG (avec alpha) |

### 12.3 Audio

| Type | Format | Sample Rate |
|------|--------|-------------|
| Musique | MP3/OGG | 44100 Hz |
| SFX | WAV | 44100 Hz |

### 12.4 Fonts

- **Bebas Neue** (titres, scores)
- **Poppins** (UI, texte)

---

## 13. BUILD ET DÉPLOIEMENT

### 13.1 Configuration Android

```
Player Settings > Android:
├── Package Name: com.ultimesgriots.mariamjongle
├── Minimum API Level: Android 7.0 (API 24)
├── Target API Level: Android 13 (API 33)
├── Scripting Backend: IL2CPP
├── Target Architectures: ARM64, ARMv7
├── Internet Access: Required
└── Write Permission: External (SD Card)
```

### 13.2 Configuration iOS

```
Player Settings > iOS:
├── Bundle Identifier: com.ultimesgriots.mariamjongle
├── Target minimum iOS Version: 13.0
├── Target SDK: Device SDK
├── Scripting Backend: IL2CPP
├── Architecture: ARM64
└── Requires ARKit support: No
```

### 13.3 Optimisations mobiles

```
Quality Settings:
├── Texture Quality: Half Res
├── Anisotropic Textures: Per Texture
├── Anti Aliasing: 2x
├── Soft Particles: Off
├── Realtime Reflection Probes: Off
└── VSync: Every V Blank

Graphics:
├── Render Pipeline: URP (optimized for mobile)
├── HDR: Off
├── MSAA: 2x
└── Shadows: Hard Shadows Only
```

### 13.4 Packages requis

```json
{
  "dependencies": {
    "com.unity.render-pipelines.universal": "14.0.x",
    "com.unity.textmeshpro": "3.0.x",
    "com.unity.inputsystem": "1.7.x",
    "com.unity.mobile.notifications": "2.3.x",
    "com.unity.ads": "4.4.x",
    "com.unity.purchasing": "4.9.x"
  }
}
```

---

## 📝 CHECKLIST DE DÉVELOPPEMENT

### Phase 1 : Prototype (2 semaines)
- [ ] Setup projet Unity 6 avec URP
- [ ] Créer structure de dossiers
- [ ] Implémenter GameManager
- [ ] Implémenter InputManager
- [ ] Créer UI de base (4 boutons + 4 barres)
- [ ] Implémenter BarController
- [ ] Implémenter ScoreSystem
- [ ] Placeholder pour Mariam (cube)
- [ ] Placeholder pour Ball (sphere)
- [ ] Test gameplay de base

### Phase 2 : Personnage 3D (1 semaine)
- [ ] Modéliser Mariam dans Blender
- [ ] Rig avec Mixamo
- [ ] Créer animations (Idle, Hit*, Fail)
- [ ] Importer dans Unity
- [ ] Setup Animator Controller
- [ ] Implémenter MariamController
- [ ] Synchroniser animations avec gameplay

### Phase 3 : Physique de la balle (1 semaine)
- [ ] Implémenter BallController
- [ ] Trajectoires par membre
- [ ] Squash & Stretch
- [ ] Trail effect
- [ ] Synchroniser avec animations Mariam

### Phase 4 : Système de combo (1 semaine)
- [ ] Implémenter ComboSystem
- [ ] Implémenter StarController
- [ ] UI des étoiles sur les barres
- [ ] Effets visuels de combo
- [ ] Récompenses de combo

### Phase 5 : Audio (1 semaine)
- [ ] Implémenter AudioManager
- [ ] Créer/obtenir musique coupé-décalé
- [ ] Créer SFX
- [ ] Intégrer audio au gameplay
- [ ] Musique adaptative (BPM)

### Phase 6 : Polish (1 semaine)
- [ ] Écran titre
- [ ] Écran Game Over
- [ ] Effets visuels (VFX)
- [ ] Écran de pause
- [ ] Sauvegarde high score
- [ ] Optimisation mobile

### Phase 7 : Contenu (2 semaines)
- [ ] Créer système de niveaux
- [ ] Créer 16 niveaux Monde 1
- [ ] Écran World Map
- [ ] Système de progression
- [ ] Boutique (équipement)

### Phase 8 : Monétisation & Publication (1 semaine)
- [ ] Intégrer Unity Ads
- [ ] Système de vies
- [ ] IAP (In-App Purchases)
- [ ] Build Android
- [ ] Build iOS
- [ ] Tests sur devices réels
- [ ] Publication stores

---

## 🎮 COMMANDES UTILES

### Créer le projet Unity

```bash
# Via Unity Hub CLI
unity-hub -- --headless create -p "MariamJongle" -t "3D (URP)"
```

### Structure de base avec Claude Code

```bash
# Créer la structure de dossiers
mkdir -p Assets/_Project/{Animations,Audio,Materials,Models,Prefabs,Scenes,Scripts,ScriptableObjects,Textures,Shaders}
mkdir -p Assets/_Project/Scripts/{Core,Gameplay,UI,Audio,Data,Input,Utils}
mkdir -p Assets/_Project/Audio/{Music,SFX}
```

---

**FIN DU DOCUMENT DE SPÉCIFICATIONS**

*Ce document est conçu pour être utilisé avec Claude Code pour générer le projet Unity complet.*
