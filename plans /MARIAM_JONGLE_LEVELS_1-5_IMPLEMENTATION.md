# 🎮 MARIAM JONGLE - Implémentation Niveaux 1-5

> **Document d'implémentation immédiate pour Claude Code**
> Version: 1.0
> Scope: Niveaux 1-1 à 1-5 du Monde 1 (Abidjan)
> 
> ⚠️ Ce document est auto-suffisant pour implémenter les 5 premiers niveaux.
> Pour la vision complète, voir: MARIAM_JONGLE_LEVELS_COMPLETE.md

---

## 📋 TABLE DES MATIÈRES

1. [Objectif de cette implémentation](#1-objectif-de-cette-implémentation)
2. [Architecture requise](#2-architecture-requise)
3. [ScriptableObjects à créer](#3-scriptableobjects-à-créer)
4. [Scripts C# complets](#4-scripts-c-complets)
5. [Données des 5 niveaux](#5-données-des-5-niveaux)
6. [Configuration Unity](#6-configuration-unity)
7. [Tests et validation](#7-tests-et-validation)

---

## 1. OBJECTIF DE CETTE IMPLÉMENTATION

### 1.1 Scope des niveaux 1-5

```
MONDE 1 : ABIDJAN - Les 5 premiers niveaux
├── 1-1: Plateau (Tutoriel) - Objectif Score
├── 1-2: Adjamé - Objectif Score
├── 1-3: Treichville - Objectif Survie
├── 1-4: Marcory - Objectif Score (Repos)
└── 1-5: Cocody - Objectif Combo (Introduction aux étoiles)
```

### 1.2 Fonctionnalités couvertes

| Fonctionnalité | Implémentée | Notes |
|----------------|-------------|-------|
| Système de niveaux | ✅ Oui | LevelData, LevelManager |
| Objectif Score | ✅ Oui | Atteindre X points |
| Objectif Survie | ✅ Oui | Tenir X secondes |
| Objectif Combo | ✅ Oui | Attraper X étoiles |
| Vitesse constante | ✅ Oui | SPEED_CONSTANT |
| Pattern aléatoire | ✅ Oui | PATTERN_RANDOM |
| Pattern séquence | ✅ Oui | PATTERN_SEQUENCE |
| Système 3 étoiles | ✅ Oui | Seuils de performance |
| Progression | ✅ Oui | Déblocage niveau suivant |
| Personnage Mariam | ✅ Oui | Stats de base |
| Chaussures de base | ✅ Oui | 2 chaussures starter |
| Balles de base | ✅ Oui | 2 balles starter |
| Environnement Abidjan | ✅ Oui | Soleil, pas d'effets spéciaux |

### 1.3 Fonctionnalités NON couvertes (pour plus tard)

- Objectifs: Member, Perfect, Flawless, Countdown, Mystery
- Vitesses: Wave, Burst, Progressive, Inverse
- Patterns: Double, Triple, Burst, Silence, PingPong, Stairs
- Éléments spéciaux: Gel, Feu, Fantôme, etc.
- Modificateurs de niveau
- Boss
- Personnages Hassan et Benjamin
- Chaussures/Balles rares et légendaires
- Environnements avec effets (vent, pluie, etc.)

---

## 2. ARCHITECTURE REQUISE

### 2.1 Structure des dossiers

```
Assets/_Project/
├── ScriptableObjects/
│   ├── Levels/
│   │   ├── World1/
│   │   │   ├── Level_1_1_Plateau.asset
│   │   │   ├── Level_1_2_Adjame.asset
│   │   │   ├── Level_1_3_Treichville.asset
│   │   │   ├── Level_1_4_Marcory.asset
│   │   │   └── Level_1_5_Cocody.asset
│   │   └── LevelDatabase.asset
│   │
│   ├── Objectives/
│   │   ├── ScoreObjective_Template.asset
│   │   ├── SurvivalObjective_Template.asset
│   │   └── ComboObjective_Template.asset
│   │
│   ├── Patterns/
│   │   ├── Pattern_Random.asset
│   │   └── Pattern_Sequence.asset
│   │
│   ├── Characters/
│   │   └── Character_Mariam.asset
│   │
│   ├── Equipment/
│   │   ├── Shoes/
│   │   │   ├── Shoe_Tong_Basic.asset
│   │   │   └── Shoe_Leke_Basic.asset
│   │   └── Balls/
│   │       ├── Ball_Cloth.asset
│   │       └── Ball_Orange.asset
│   │
│   └── Environments/
│       └── Environment_Abidjan.asset
│
├── Scripts/
│   ├── Data/
│   │   ├── LevelData.cs
│   │   ├── LevelObjective.cs
│   │   ├── ScoreObjective.cs
│   │   ├── SurvivalObjective.cs
│   │   ├── ComboObjective.cs
│   │   ├── StarPatternData.cs
│   │   ├── CharacterData.cs
│   │   ├── ShoeData.cs
│   │   ├── BallData.cs
│   │   ├── EnvironmentData.cs
│   │   └── LevelDatabase.cs
│   │
│   ├── Systems/
│   │   ├── LevelManager.cs
│   │   ├── LevelLoader.cs
│   │   ├── ObjectiveTracker.cs
│   │   ├── StarPatternController.cs
│   │   └── ProgressionManager.cs
│   │
│   └── Gameplay/
│       └── GameplayState.cs
│
└── Scenes/
    └── Gameplay.unity
```

### 2.2 Dépendances entre scripts

```
┌─────────────────────────────────────────────────────────────────┐
│                         NIVEAU                                  │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  LevelManager ─────────────────────────────────────────────┐    │
│       │                                                    │    │
│       ├──→ LevelData (ScriptableObject)                   │    │
│       │        │                                          │    │
│       │        ├──→ LevelObjective (abstract)             │    │
│       │        │        ├──→ ScoreObjective               │    │
│       │        │        ├──→ SurvivalObjective            │    │
│       │        │        └──→ ComboObjective               │    │
│       │        │                                          │    │
│       │        ├──→ StarPatternData                       │    │
│       │        │                                          │    │
│       │        └──→ EnvironmentData                       │    │
│       │                                                    │    │
│       ├──→ ObjectiveTracker                               │    │
│       │        │                                          │    │
│       │        └──→ GameplayState ←───────────────────────┤    │
│       │                                                    │    │
│       ├──→ StarPatternController                          │    │
│       │                                                    │    │
│       └──→ ProgressionManager                             │    │
│                │                                           │    │
│                └──→ PlayerPrefs (sauvegarde)              │    │
│                                                            │    │
└────────────────────────────────────────────────────────────┘    │
                                                                  │
┌─────────────────────────────────────────────────────────────────┐
│                      ÉQUIPEMENT                                 │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  CharacterData ──→ Appliqué à GameplayController               │
│  ShoeData ───────→ Modifie BarSystem                           │
│  BallData ───────→ Modifie BallController                      │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## 3. SCRIPTABLEOBJECTS À CRÉER

### 3.1 LevelData.cs

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "Level", menuName = "MariamJongle/Levels/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        [Tooltip("ID unique du niveau (ex: 1-3)")]
        public string levelId;
        
        [Tooltip("Nom affiché du niveau")]
        public string levelName;
        
        [Tooltip("Nom de la zone/quartier")]
        public string locationName;
        
        [TextArea(2, 4)]
        [Tooltip("Description affichée au joueur")]
        public string description;
        
        [Tooltip("Index du monde (1 = Abidjan)")]
        [Range(1, 6)]
        public int worldIndex = 1;
        
        [Tooltip("Index du niveau dans le monde (1-16)")]
        [Range(1, 16)]
        public int levelIndex = 1;
        
        [Tooltip("Vignette du niveau")]
        public Sprite thumbnail;
        
        [Header("=== OBJECTIF ===")]
        [Tooltip("L'objectif à accomplir pour réussir le niveau")]
        public LevelObjective objective;
        
        [Header("=== DIFFICULTÉ ===")]
        [Tooltip("Multiplicateur de vitesse des barres (1.0 = normal)")]
        [Range(0.5f, 2.0f)]
        public float baseSpeedMultiplier = 1.0f;
        
        [Tooltip("Type de courbe de vitesse")]
        public SpeedType speedType = SpeedType.Constant;
        
        [Tooltip("Pattern d'apparition des étoiles")]
        public StarPatternData starPattern;
        
        [Tooltip("Intervalle de base entre les étoiles (secondes)")]
        [Range(1f, 5f)]
        public float starSpawnInterval = 3f;
        
        [Header("=== CONTRAINTES ===")]
        [Tooltip("Le bouton PIED est-il actif?")]
        public bool piedEnabled = true;
        
        [Tooltip("Le bouton TÊTE est-il actif?")]
        public bool teteEnabled = true;
        
        [Tooltip("Le bouton ÉPAULE est-il actif?")]
        public bool epauleEnabled = true;
        
        [Header("=== ENVIRONNEMENT ===")]
        [Tooltip("Données de l'environnement visuel")]
        public EnvironmentData environment;
        
        [Tooltip("Musique spécifique (null = musique par défaut de l'environnement)")]
        public AudioClip musicOverride;
        
        [Header("=== RÉCOMPENSES ===")]
        [Tooltip("Cauris gagnés en complétant le niveau")]
        [Range(10, 500)]
        public int baseCaurisReward = 20;
        
        [Tooltip("Cauris bonus par étoile")]
        [Range(5, 50)]
        public int caurisPerStar = 10;
        
        [Header("=== DEBUG ===")]
        [Tooltip("Difficulté calculée (lecture seule)")]
        [Range(0f, 1f)]
        public float calculatedDifficulty;
        
        /// <summary>
        /// Calcule la difficulté du niveau (0 à 1)
        /// </summary>
        public float CalculateDifficulty()
        {
            float diff = 0f;
            
            // Base: position dans le monde
            diff += (levelIndex - 1) / 16f * 0.3f;
            
            // Vitesse
            diff += (baseSpeedMultiplier - 0.5f) / 1.5f * 0.3f;
            
            // Objectif
            if (objective != null)
            {
                diff += objective.GetDifficultyContribution() * 0.2f;
            }
            
            // Contraintes (membres désactivés = plus difficile)
            if (!piedEnabled) diff += 0.1f;
            if (!teteEnabled) diff += 0.1f;
            if (!epauleEnabled) diff += 0.1f;
            
            calculatedDifficulty = Mathf.Clamp01(diff);
            return calculatedDifficulty;
        }
        
        /// <summary>
        /// Retourne le nombre total de cauris possibles
        /// </summary>
        public int GetMaxCauris()
        {
            return baseCaurisReward + (caurisPerStar * 3);
        }
        
        private void OnValidate()
        {
            // Auto-générer l'ID si vide
            if (string.IsNullOrEmpty(levelId))
            {
                levelId = $"{worldIndex}-{levelIndex}";
            }
            
            // Recalculer la difficulté
            CalculateDifficulty();
        }
    }
    
    public enum SpeedType
    {
        [Tooltip("Vitesse constante tout au long du niveau")]
        Constant,
        
        [Tooltip("Chaque barre a une vitesse différente")]
        Staggered,
        
        [Tooltip("La vitesse monte et descend en vagues")]
        Wave,
        
        [Tooltip("Périodes calmes puis explosions de vitesse")]
        Burst,
        
        [Tooltip("Commence lent et accélère progressivement")]
        Progressive,
        
        [Tooltip("Commence rapide et ralentit")]
        Inverse
    }
}
```

### 3.2 LevelObjective.cs (classe abstraite)

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    public abstract class LevelObjective : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string objectiveId;
        public string displayName;
        
        [TextArea(1, 2)]
        public string description;
        
        public Sprite icon;
        
        [Header("=== SEUILS D'ÉTOILES ===")]
        [Tooltip("Seuil pour obtenir 1 étoile")]
        public int star1Threshold;
        
        [Tooltip("Seuil pour obtenir 2 étoiles")]
        public int star2Threshold;
        
        [Tooltip("Seuil pour obtenir 3 étoiles")]
        public int star3Threshold;
        
        /// <summary>
        /// Vérifie si l'objectif est atteint
        /// </summary>
        public abstract bool IsCompleted(GameplayState state);
        
        /// <summary>
        /// Retourne la progression (0 à 1)
        /// </summary>
        public abstract float GetProgress(GameplayState state);
        
        /// <summary>
        /// Retourne le texte de progression à afficher
        /// </summary>
        public abstract string GetProgressText(GameplayState state);
        
        /// <summary>
        /// Calcule le nombre d'étoiles obtenues
        /// </summary>
        public abstract int CalculateStars(GameplayState state);
        
        /// <summary>
        /// Contribution à la difficulté (0 à 1)
        /// </summary>
        public virtual float GetDifficultyContribution()
        {
            return 0.5f;
        }
        
        /// <summary>
        /// Retourne le texte de l'objectif principal
        /// </summary>
        public abstract string GetObjectiveText();
    }
}
```

### 3.3 ScoreObjective.cs

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "ScoreObjective", menuName = "MariamJongle/Objectives/Score")]
    public class ScoreObjective : LevelObjective
    {
        [Header("=== OBJECTIF SCORE ===")]
        [Tooltip("Score minimum pour réussir le niveau")]
        public int targetScore = 1000;
        
        public override bool IsCompleted(GameplayState state)
        {
            return state.currentScore >= targetScore;
        }
        
        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)state.currentScore / targetScore);
        }
        
        public override string GetProgressText(GameplayState state)
        {
            return $"{state.currentScore:N0} / {targetScore:N0}";
        }
        
        public override int CalculateStars(GameplayState state)
        {
            if (state.currentScore >= star3Threshold) return 3;
            if (state.currentScore >= star2Threshold) return 2;
            if (state.currentScore >= star1Threshold) return 1;
            return 0;
        }
        
        public override string GetObjectiveText()
        {
            return $"Score: {targetScore:N0} pts";
        }
        
        public override float GetDifficultyContribution()
        {
            // Plus le score est élevé, plus c'est difficile
            return Mathf.Clamp01(targetScore / 10000f);
        }
        
        private void OnValidate()
        {
            // S'assurer que les seuils sont cohérents
            if (star1Threshold < targetScore) star1Threshold = targetScore;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
```

### 3.4 SurvivalObjective.cs

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "SurvivalObjective", menuName = "MariamJongle/Objectives/Survival")]
    public class SurvivalObjective : LevelObjective
    {
        [Header("=== OBJECTIF SURVIE ===")]
        [Tooltip("Temps minimum de survie en secondes")]
        public float targetTime = 60f;
        
        public override bool IsCompleted(GameplayState state)
        {
            return state.elapsedTime >= targetTime;
        }
        
        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01(state.elapsedTime / targetTime);
        }
        
        public override string GetProgressText(GameplayState state)
        {
            int currentSec = Mathf.FloorToInt(state.elapsedTime);
            int targetSec = Mathf.FloorToInt(targetTime);
            return $"{currentSec}s / {targetSec}s";
        }
        
        public override int CalculateStars(GameplayState state)
        {
            if (state.elapsedTime >= star3Threshold) return 3;
            if (state.elapsedTime >= star2Threshold) return 2;
            if (state.elapsedTime >= star1Threshold) return 1;
            return 0;
        }
        
        public override string GetObjectiveText()
        {
            return $"Survie: {targetTime:F0} secondes";
        }
        
        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetTime / 120f);
        }
        
        private void OnValidate()
        {
            if (star1Threshold < targetTime) star1Threshold = Mathf.RoundToInt(targetTime);
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
```

### 3.5 ComboObjective.cs

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "ComboObjective", menuName = "MariamJongle/Objectives/Combo")]
    public class ComboObjective : LevelObjective
    {
        [Header("=== OBJECTIF COMBO ===")]
        [Tooltip("Nombre d'étoiles à collecter")]
        public int targetStars = 10;
        
        public override bool IsCompleted(GameplayState state)
        {
            return state.starsCollected >= targetStars;
        }
        
        public override float GetProgress(GameplayState state)
        {
            return Mathf.Clamp01((float)state.starsCollected / targetStars);
        }
        
        public override string GetProgressText(GameplayState state)
        {
            return $"⭐ {state.starsCollected} / {targetStars}";
        }
        
        public override int CalculateStars(GameplayState state)
        {
            if (state.starsCollected >= star3Threshold) return 3;
            if (state.starsCollected >= star2Threshold) return 2;
            if (state.starsCollected >= star1Threshold) return 1;
            return 0;
        }
        
        public override string GetObjectiveText()
        {
            return $"Collecte: {targetStars} étoiles";
        }
        
        public override float GetDifficultyContribution()
        {
            return Mathf.Clamp01(targetStars / 30f);
        }
        
        private void OnValidate()
        {
            if (star1Threshold < targetStars) star1Threshold = targetStars;
            if (star2Threshold < star1Threshold) star2Threshold = star1Threshold;
            if (star3Threshold < star2Threshold) star3Threshold = star2Threshold;
        }
    }
}
```

### 3.6 StarPatternData.cs

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "StarPattern", menuName = "MariamJongle/Patterns/Star Pattern")]
    public class StarPatternData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string patternId;
        public string displayName;
        
        [Header("=== TYPE DE PATTERN ===")]
        public PatternType patternType = PatternType.Random;
        
        [Header("=== TIMING ===")]
        [Tooltip("Intervalle de base entre les étoiles (secondes)")]
        [Range(1f, 6f)]
        public float baseInterval = 3f;
        
        [Tooltip("Variation aléatoire de l'intervalle")]
        [Range(0f, 2f)]
        public float intervalVariation = 0.5f;
        
        [Header("=== SÉQUENCE (pour pattern Sequence) ===")]
        [Tooltip("Ordre des membres pour le pattern séquence")]
        public MemberType[] sequence = new MemberType[] 
        { 
            MemberType.Pied, 
            MemberType.Tete, 
            MemberType.Epaule 
        };
        
        [Header("=== DURÉE DES ÉTOILES ===")]
        [Tooltip("Combien de temps l'étoile reste visible")]
        [Range(2f, 6f)]
        public float starDuration = 4f;
        
        /// <summary>
        /// Retourne le prochain membre où faire apparaître une étoile
        /// </summary>
        public MemberType GetNextMember(int currentIndex)
        {
            switch (patternType)
            {
                case PatternType.Random:
                    MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
                    return members[Random.Range(0, members.Length)];
                    
                case PatternType.Sequence:
                    return sequence[currentIndex % sequence.Length];
                    
                default:
                    return MemberType.Pied;
            }
        }
        
        /// <summary>
        /// Retourne le délai avant la prochaine étoile
        /// </summary>
        public float GetNextDelay()
        {
            float variation = Random.Range(-intervalVariation, intervalVariation);
            return Mathf.Max(0.5f, baseInterval + variation);
        }
    }
    
    public enum PatternType
    {
        [Tooltip("Étoiles sur des membres aléatoires")]
        Random,
        
        [Tooltip("Étoiles suivent une séquence définie")]
        Sequence,
        
        [Tooltip("2 étoiles simultanées")]
        Double,
        
        [Tooltip("3 étoiles simultanées")]
        Triple,
        
        [Tooltip("Rafale d'étoiles rapides")]
        Burst,
        
        [Tooltip("Longue pause puis explosion")]
        Silence,
        
        [Tooltip("Alterne entre 2 membres")]
        PingPong,
        
        [Tooltip("Monte puis descend")]
        Stairs
    }
    
    public enum MemberType
    {
        Pied,
        Tete,
        Epaule,
        Bonus
    }
}
```

### 3.7 GameplayState.cs

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace MariamJongle.Data
{
    [System.Serializable]
    public class GameplayState
    {
        [Header("=== SCORE ===")]
        public int currentScore;
        public int highScore;
        
        [Header("=== TEMPS ===")]
        public float elapsedTime;
        public float remainingTime;
        
        [Header("=== COMBO ===")]
        public int currentCombo;
        public int maxCombo;
        public int starsCollected;
        public int missedStars;
        
        [Header("=== TAPS PAR MEMBRE ===")]
        public int piedTaps;
        public int teteTaps;
        public int epauleTaps;
        public int bonusTaps;
        
        [Header("=== QUALITÉ DES TAPS ===")]
        public int totalTaps;
        public int normalTaps;
        public int goodTaps;
        public int perfectTaps;
        public int clutchTaps;
        
        [Header("=== ÉTAT DU JEU ===")]
        public bool isPlaying;
        public bool isPaused;
        public bool isGameOver;
        public bool isVictory;
        
        /// <summary>
        /// Remet à zéro l'état pour une nouvelle partie
        /// </summary>
        public void Reset()
        {
            currentScore = 0;
            elapsedTime = 0f;
            remainingTime = 0f;
            
            currentCombo = 0;
            maxCombo = 0;
            starsCollected = 0;
            missedStars = 0;
            
            piedTaps = 0;
            teteTaps = 0;
            epauleTaps = 0;
            bonusTaps = 0;
            
            totalTaps = 0;
            normalTaps = 0;
            goodTaps = 0;
            perfectTaps = 0;
            clutchTaps = 0;
            
            isPlaying = false;
            isPaused = false;
            isGameOver = false;
            isVictory = false;
        }
        
        /// <summary>
        /// Ajoute un tap et met à jour les stats
        /// </summary>
        public void RegisterTap(MemberType member, TapQuality quality)
        {
            totalTaps++;
            
            switch (member)
            {
                case MemberType.Pied: piedTaps++; break;
                case MemberType.Tete: teteTaps++; break;
                case MemberType.Epaule: epauleTaps++; break;
                case MemberType.Bonus: bonusTaps++; break;
            }
            
            switch (quality)
            {
                case TapQuality.Normal: normalTaps++; break;
                case TapQuality.Good: goodTaps++; break;
                case TapQuality.Perfect: perfectTaps++; break;
                case TapQuality.Clutch: clutchTaps++; break;
            }
        }
        
        /// <summary>
        /// Collecte une étoile et met à jour le combo
        /// </summary>
        public void CollectStar()
        {
            starsCollected++;
            currentCombo++;
            
            if (currentCombo > maxCombo)
            {
                maxCombo = currentCombo;
            }
        }
        
        /// <summary>
        /// Rate une étoile et casse le combo
        /// </summary>
        public void MissStar()
        {
            missedStars++;
            currentCombo = 0;
        }
        
        /// <summary>
        /// Retourne les taps pour un membre spécifique
        /// </summary>
        public int GetMemberTaps(MemberType member)
        {
            return member switch
            {
                MemberType.Pied => piedTaps,
                MemberType.Tete => teteTaps,
                MemberType.Epaule => epauleTaps,
                MemberType.Bonus => bonusTaps,
                _ => 0
            };
        }
    }
    
    public enum TapQuality
    {
        Normal,     // Barre > 40%
        Good,       // Barre 20-40%
        Perfect,    // Barre 10-20%
        Clutch      // Barre < 10%
    }
}
```

### 3.8 CharacterData.cs (simplifié pour Mariam)

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "Character", menuName = "MariamJongle/Characters/Character")]
    public class CharacterData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string characterId;
        public string displayName;
        public string title;
        
        [TextArea(2, 4)]
        public string description;
        
        public Sprite portrait;
        public GameObject prefab;
        
        [Header("=== DÉBLOCAGE ===")]
        public bool isUnlockedByDefault = true;
        public int unlockCost;
        public string unlockRequirement;
        
        [Header("=== STATS DE BASE ===")]
        [Tooltip("Modificateur vitesse barre PIED (1.0 = normal, 0.8 = 20% plus lent)")]
        [Range(0.5f, 1.5f)]
        public float piedSpeedMod = 1.0f;
        
        [Tooltip("Modificateur vitesse barre TÊTE")]
        [Range(0.5f, 1.5f)]
        public float teteSpeedMod = 1.0f;
        
        [Tooltip("Modificateur vitesse barre ÉPAULE")]
        [Range(0.5f, 1.5f)]
        public float epauleSpeedMod = 1.0f;
        
        [Header("=== BONUS PASSIFS ===")]
        [Tooltip("Multiplicateur de durée de combo")]
        [Range(1.0f, 1.5f)]
        public float comboMultiplier = 1.0f;
        
        [Tooltip("Bonus de fréquence d'étoiles (0.15 = +15%)")]
        [Range(0f, 0.3f)]
        public float starFrequencyBonus = 0f;
        
        [Tooltip("Bonus de score (0.1 = +10%)")]
        [Range(0f, 0.3f)]
        public float scoreBonus = 0f;
        
        [Header("=== AUDIO ===")]
        public AudioClip[] voiceClutch;
        public AudioClip[] voiceCombo5;
        public AudioClip[] voiceCombo10;
        public AudioClip[] voiceGameOver;
        
        /// <summary>
        /// Retourne la moyenne des modificateurs de vitesse
        /// </summary>
        public float GetAverageSpeedMod()
        {
            return (piedSpeedMod + teteSpeedMod + epauleSpeedMod) / 3f;
        }
    }
}
```

### 3.9 ShoeData.cs (simplifié)

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "Shoe", menuName = "MariamJongle/Equipment/Shoe")]
    public class ShoeData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string shoeId;
        public string displayName;
        
        [TextArea(1, 2)]
        public string description;
        
        public Sprite icon;
        public Rarity rarity = Rarity.Common;
        
        [Header("=== PRIX ===")]
        public int caurisCost;
        public bool isUnlockedByDefault;
        
        [Header("=== MODIFICATEURS DE VITESSE ===")]
        [Tooltip("Modificateur barre PIED (-0.2 = 20% plus lent)")]
        [Range(-0.5f, 0.5f)]
        public float piedSpeedMod;
        
        [Tooltip("Modificateur toutes les barres")]
        [Range(-0.3f, 0.3f)]
        public float allBarsSpeedMod;
        
        [Header("=== BONUS ===")]
        [Tooltip("Agrandit la zone de timing parfait")]
        [Range(0f, 0.5f)]
        public float perfectZoneMod;
        
        [Tooltip("Multiplicateur de score")]
        [Range(1f, 2f)]
        public float scoreMultiplier = 1f;
        
        /// <summary>
        /// Calcule le modificateur de vitesse total pour un membre
        /// </summary>
        public float GetSpeedModForMember(MemberType member)
        {
            float mod = allBarsSpeedMod;
            
            if (member == MemberType.Pied)
            {
                mod += piedSpeedMod;
            }
            
            return 1f + mod;
        }
    }
    
    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
        Mythic
    }
}
```

### 3.10 BallData.cs (simplifié)

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "Ball", menuName = "MariamJongle/Equipment/Ball")]
    public class BallData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string ballId;
        public string displayName;
        
        [TextArea(1, 2)]
        public string description;
        
        public Sprite icon;
        public Rarity rarity = Rarity.Common;
        
        [Header("=== PRIX ===")]
        public int caurisCost;
        public bool isUnlockedByDefault;
        
        [Header("=== PHYSIQUE ===")]
        [Tooltip("Multiplicateur de gravité (0.5 = flotte, 1.5 = tombe vite)")]
        [Range(0.3f, 2.5f)]
        public float gravityMultiplier = 1f;
        
        [Tooltip("Multiplicateur de rebond")]
        [Range(0.5f, 2f)]
        public float bounceMultiplier = 1f;
        
        [Tooltip("Multiplicateur de taille")]
        [Range(0.5f, 1.5f)]
        public float sizeMultiplier = 1f;
        
        [Header("=== GAMEPLAY ===")]
        [Tooltip("Modificateur vitesse des barres")]
        [Range(-0.3f, 0.3f)]
        public float barsSpeedMod;
        
        [Tooltip("Multiplicateur de score")]
        [Range(1f, 2f)]
        public float scoreMultiplier = 1f;
        
        [Header("=== VISUEL ===")]
        public GameObject prefab;
        public Material ballMaterial;
        public Color glowColor = Color.white;
    }
}
```

### 3.11 EnvironmentData.cs (simplifié pour Abidjan)

```csharp
using UnityEngine;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "Environment", menuName = "MariamJongle/Environments/Environment")]
    public class EnvironmentData : ScriptableObject
    {
        [Header("=== IDENTIFICATION ===")]
        public string environmentId;
        public string displayName;
        public string cityName;
        public int worldIndex;
        
        [Header("=== VISUEL ===")]
        public GameObject stagePrefab;
        public Sprite backgroundSprite;
        public Color ambientColor = Color.white;
        public Color skyColor = new Color(0.5f, 0.8f, 1f);
        
        [Header("=== ÉCLAIRAGE ===")]
        [Range(0.5f, 2f)]
        public float lightIntensity = 1f;
        public Color lightColor = Color.white;
        
        [Header("=== AUDIO ===")]
        public AudioClip ambientLoop;
        
        [Range(0f, 1f)]
        public float ambientVolume = 0.3f;
        
        public AudioClip[] musicTracks;
        
        [Header("=== EFFETS (désactivés pour Abidjan) ===")]
        public bool hasWind = false;
        public bool hasRain = false;
        public bool hasTide = false;
        
        [Header("=== DIFFICULTÉ ===")]
        [Range(0.8f, 1.5f)]
        public float difficultyModifier = 1f;
    }
}
```

### 3.12 LevelDatabase.cs

```csharp
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace MariamJongle.Data
{
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "MariamJongle/Database/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        [Header("=== TOUS LES NIVEAUX ===")]
        public List<LevelData> allLevels = new List<LevelData>();
        
        [Header("=== CONFIGURATION ===")]
        [Tooltip("Étoiles requises pour débloquer chaque monde")]
        public int[] worldUnlockStars = new int[] { 0, 20, 50, 90, 140, 200 };
        
        /// <summary>
        /// Trouve un niveau par son ID
        /// </summary>
        public LevelData GetLevelById(string levelId)
        {
            return allLevels.FirstOrDefault(l => l.levelId == levelId);
        }
        
        /// <summary>
        /// Retourne tous les niveaux d'un monde
        /// </summary>
        public List<LevelData> GetLevelsForWorld(int worldIndex)
        {
            return allLevels
                .Where(l => l.worldIndex == worldIndex)
                .OrderBy(l => l.levelIndex)
                .ToList();
        }
        
        /// <summary>
        /// Retourne le premier niveau d'un monde
        /// </summary>
        public LevelData GetFirstLevelOfWorld(int worldIndex)
        {
            return allLevels
                .Where(l => l.worldIndex == worldIndex)
                .OrderBy(l => l.levelIndex)
                .FirstOrDefault();
        }
        
        /// <summary>
        /// Retourne le niveau suivant
        /// </summary>
        public LevelData GetNextLevel(LevelData currentLevel)
        {
            // Chercher dans le même monde
            LevelData next = allLevels.FirstOrDefault(l => 
                l.worldIndex == currentLevel.worldIndex && 
                l.levelIndex == currentLevel.levelIndex + 1);
            
            if (next != null) return next;
            
            // Sinon, premier niveau du monde suivant
            return GetFirstLevelOfWorld(currentLevel.worldIndex + 1);
        }
        
        /// <summary>
        /// Vérifie si un monde est débloqué
        /// </summary>
        public bool IsWorldUnlocked(int worldIndex, int totalStars)
        {
            if (worldIndex < 1 || worldIndex > worldUnlockStars.Length) return false;
            return totalStars >= worldUnlockStars[worldIndex - 1];
        }
        
        /// <summary>
        /// Retourne le nombre d'étoiles max pour un monde
        /// </summary>
        public int GetMaxStarsForWorld(int worldIndex)
        {
            return GetLevelsForWorld(worldIndex).Count * 3;
        }
        
        #if UNITY_EDITOR
        [ContextMenu("Auto-populate from folder")]
        private void AutoPopulate()
        {
            // Chercher tous les LevelData dans le projet
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            allLevels.Clear();
            
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                LevelData level = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null)
                {
                    allLevels.Add(level);
                }
            }
            
            // Trier par monde puis par niveau
            allLevels = allLevels.OrderBy(l => l.worldIndex).ThenBy(l => l.levelIndex).ToList();
            
            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"Found {allLevels.Count} levels");
        }
        #endif
    }
}
```

---

## 4. SCRIPTS C# COMPLETS

### 4.1 LevelManager.cs

```csharp
using UnityEngine;
using UnityEngine.Events;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }
        
        [Header("=== DATABASE ===")]
        [SerializeField] private LevelDatabase levelDatabase;
        
        [Header("=== ÉQUIPEMENT ACTUEL ===")]
        [SerializeField] private CharacterData currentCharacter;
        [SerializeField] private ShoeData currentShoes;
        [SerializeField] private BallData currentBall;
        
        [Header("=== NIVEAU ACTUEL ===")]
        [SerializeField] private LevelData currentLevel;
        
        [Header("=== EVENTS ===")]
        public UnityEvent<LevelData> OnLevelLoaded;
        public UnityEvent<LevelData, int> OnLevelCompleted;  // level, stars
        public UnityEvent<LevelData> OnLevelFailed;
        
        // Accesseurs
        public LevelData CurrentLevel => currentLevel;
        public CharacterData CurrentCharacter => currentCharacter;
        public ShoeData CurrentShoes => currentShoes;
        public BallData CurrentBall => currentBall;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        /// <summary>
        /// Charge un niveau par son ID
        /// </summary>
        public void LoadLevel(string levelId)
        {
            LevelData level = levelDatabase.GetLevelById(levelId);
            if (level == null)
            {
                Debug.LogError($"Level not found: {levelId}");
                return;
            }
            
            LoadLevel(level);
        }
        
        /// <summary>
        /// Charge un niveau
        /// </summary>
        public void LoadLevel(LevelData level)
        {
            currentLevel = level;
            
            Debug.Log($"Loading level: {level.levelId} - {level.levelName}");
            
            // Appliquer les paramètres du niveau
            ApplyLevelSettings();
            
            // Notifier les autres systèmes
            OnLevelLoaded?.Invoke(level);
        }
        
        /// <summary>
        /// Applique les paramètres du niveau aux systèmes de jeu
        /// </summary>
        private void ApplyLevelSettings()
        {
            // Calculer le multiplicateur de vitesse final
            float speedMultiplier = CalculateFinalSpeedMultiplier();
            
            // Appliquer aux barres (via BarSystem)
            if (BarSystem.Instance != null)
            {
                BarSystem.Instance.SetSpeedMultiplier(speedMultiplier);
                BarSystem.Instance.SetMemberEnabled(MemberType.Pied, currentLevel.piedEnabled);
                BarSystem.Instance.SetMemberEnabled(MemberType.Tete, currentLevel.teteEnabled);
                BarSystem.Instance.SetMemberEnabled(MemberType.Epaule, currentLevel.epauleEnabled);
            }
            
            // Appliquer le pattern d'étoiles
            if (StarPatternController.Instance != null && currentLevel.starPattern != null)
            {
                StarPatternController.Instance.SetPattern(currentLevel.starPattern);
                StarPatternController.Instance.SetSpawnInterval(currentLevel.starSpawnInterval);
            }
            
            // Appliquer l'environnement
            if (EnvironmentManager.Instance != null && currentLevel.environment != null)
            {
                EnvironmentManager.Instance.LoadEnvironment(currentLevel.environment);
            }
            
            // Configurer l'objectif
            if (ObjectiveTracker.Instance != null)
            {
                ObjectiveTracker.Instance.SetObjective(currentLevel.objective);
            }
        }
        
        /// <summary>
        /// Calcule le multiplicateur de vitesse final
        /// </summary>
        public float CalculateFinalSpeedMultiplier()
        {
            float speed = currentLevel.baseSpeedMultiplier;
            
            // Modificateurs du personnage
            if (currentCharacter != null)
            {
                speed *= currentCharacter.GetAverageSpeedMod();
            }
            
            // Modificateurs des chaussures
            if (currentShoes != null)
            {
                speed *= (1f + currentShoes.allBarsSpeedMod);
            }
            
            // Modificateurs de la balle
            if (currentBall != null)
            {
                speed *= (1f + currentBall.barsSpeedMod);
            }
            
            // Modificateurs de l'environnement
            if (currentLevel.environment != null)
            {
                speed *= currentLevel.environment.difficultyModifier;
            }
            
            return speed;
        }
        
        /// <summary>
        /// Calcule le multiplicateur de vitesse pour un membre spécifique
        /// </summary>
        public float GetSpeedMultiplierForMember(MemberType member)
        {
            float speed = CalculateFinalSpeedMultiplier();
            
            // Modificateurs spécifiques au personnage
            if (currentCharacter != null)
            {
                speed *= member switch
                {
                    MemberType.Pied => currentCharacter.piedSpeedMod,
                    MemberType.Tete => currentCharacter.teteSpeedMod,
                    MemberType.Epaule => currentCharacter.epauleSpeedMod,
                    _ => 1f
                };
            }
            
            // Modificateurs spécifiques aux chaussures
            if (currentShoes != null)
            {
                speed *= currentShoes.GetSpeedModForMember(member);
            }
            
            return speed;
        }
        
        /// <summary>
        /// Appelé quand le niveau est terminé
        /// </summary>
        public void CompleteLevel(GameplayState state)
        {
            if (currentLevel.objective.IsCompleted(state))
            {
                int stars = currentLevel.objective.CalculateStars(state);
                
                // Sauvegarder la progression
                ProgressionManager.Instance.SaveLevelProgress(
                    currentLevel.levelId, 
                    stars, 
                    state.currentScore
                );
                
                // Calculer les récompenses
                int cauris = currentLevel.baseCaurisReward + (currentLevel.caurisPerStar * stars);
                ProgressionManager.Instance.AddCauris(cauris);
                
                OnLevelCompleted?.Invoke(currentLevel, stars);
                
                Debug.Log($"Level completed! Stars: {stars}, Cauris: {cauris}");
            }
            else
            {
                OnLevelFailed?.Invoke(currentLevel);
                Debug.Log("Level failed!");
            }
        }
        
        /// <summary>
        /// Charge le niveau suivant
        /// </summary>
        public void LoadNextLevel()
        {
            LevelData next = levelDatabase.GetNextLevel(currentLevel);
            if (next != null)
            {
                LoadLevel(next);
            }
            else
            {
                Debug.Log("No more levels!");
            }
        }
        
        /// <summary>
        /// Rejoue le niveau actuel
        /// </summary>
        public void ReplayLevel()
        {
            LoadLevel(currentLevel);
        }
        
        /// <summary>
        /// Change l'équipement
        /// </summary>
        public void SetCharacter(CharacterData character)
        {
            currentCharacter = character;
        }
        
        public void SetShoes(ShoeData shoes)
        {
            currentShoes = shoes;
        }
        
        public void SetBall(BallData ball)
        {
            currentBall = ball;
        }
    }
}
```

### 4.2 ObjectiveTracker.cs

```csharp
using UnityEngine;
using UnityEngine.Events;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    public class ObjectiveTracker : MonoBehaviour
    {
        public static ObjectiveTracker Instance { get; private set; }
        
        [Header("=== OBJECTIF ACTUEL ===")]
        [SerializeField] private LevelObjective currentObjective;
        
        [Header("=== ÉTAT ===")]
        [SerializeField] private GameplayState gameState;
        
        [Header("=== EVENTS ===")]
        public UnityEvent<float> OnProgressChanged;  // 0 to 1
        public UnityEvent<string> OnProgressTextChanged;
        public UnityEvent OnObjectiveCompleted;
        
        private bool hasNotifiedCompletion = false;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        /// <summary>
        /// Définit l'objectif à suivre
        /// </summary>
        public void SetObjective(LevelObjective objective)
        {
            currentObjective = objective;
            hasNotifiedCompletion = false;
            
            // Notifier l'UI
            UpdateProgress();
        }
        
        /// <summary>
        /// Met à jour la référence au GameplayState
        /// </summary>
        public void SetGameState(GameplayState state)
        {
            gameState = state;
        }
        
        private void Update()
        {
            if (currentObjective == null || gameState == null) return;
            if (!gameState.isPlaying) return;
            
            UpdateProgress();
            CheckCompletion();
        }
        
        private void UpdateProgress()
        {
            if (currentObjective == null || gameState == null) return;
            
            float progress = currentObjective.GetProgress(gameState);
            string progressText = currentObjective.GetProgressText(gameState);
            
            OnProgressChanged?.Invoke(progress);
            OnProgressTextChanged?.Invoke(progressText);
        }
        
        private void CheckCompletion()
        {
            if (hasNotifiedCompletion) return;
            
            if (currentObjective.IsCompleted(gameState))
            {
                hasNotifiedCompletion = true;
                OnObjectiveCompleted?.Invoke();
            }
        }
        
        /// <summary>
        /// Retourne le texte de l'objectif
        /// </summary>
        public string GetObjectiveText()
        {
            return currentObjective?.GetObjectiveText() ?? "";
        }
        
        /// <summary>
        /// Retourne le nombre d'étoiles actuelles
        /// </summary>
        public int GetCurrentStars()
        {
            if (currentObjective == null || gameState == null) return 0;
            return currentObjective.CalculateStars(gameState);
        }
        
        /// <summary>
        /// Vérifie si l'objectif est atteint
        /// </summary>
        public bool IsObjectiveCompleted()
        {
            if (currentObjective == null || gameState == null) return false;
            return currentObjective.IsCompleted(gameState);
        }
    }
}
```

### 4.3 StarPatternController.cs

```csharp
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    public class StarPatternController : MonoBehaviour
    {
        public static StarPatternController Instance { get; private set; }
        
        [Header("=== PATTERN ACTUEL ===")]
        [SerializeField] private StarPatternData currentPattern;
        
        [Header("=== CONFIGURATION ===")]
        [SerializeField] private float spawnInterval = 3f;
        [SerializeField] private float speedMultiplier = 1f;
        
        [Header("=== EVENTS ===")]
        public UnityEvent<MemberType> OnStarSpawn;
        public UnityEvent<MemberType[]> OnMultiStarSpawn;
        
        private int sequenceIndex = 0;
        private bool isSpawning = false;
        private Coroutine spawnCoroutine;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        /// <summary>
        /// Définit le pattern d'étoiles
        /// </summary>
        public void SetPattern(StarPatternData pattern)
        {
            currentPattern = pattern;
            sequenceIndex = 0;
            
            if (pattern != null)
            {
                spawnInterval = pattern.baseInterval;
            }
        }
        
        /// <summary>
        /// Définit l'intervalle de spawn
        /// </summary>
        public void SetSpawnInterval(float interval)
        {
            spawnInterval = interval;
        }
        
        /// <summary>
        /// Définit le multiplicateur de vitesse (affecte l'intervalle)
        /// </summary>
        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = multiplier;
        }
        
        /// <summary>
        /// Démarre le spawn d'étoiles
        /// </summary>
        public void StartSpawning()
        {
            if (isSpawning) return;
            
            isSpawning = true;
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }
        
        /// <summary>
        /// Arrête le spawn d'étoiles
        /// </summary>
        public void StopSpawning()
        {
            isSpawning = false;
            
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        }
        
        private IEnumerator SpawnLoop()
        {
            // Petit délai initial
            yield return new WaitForSeconds(1.5f);
            
            while (isSpawning)
            {
                SpawnStar();
                
                // Calculer le prochain délai
                float delay = GetNextDelay();
                yield return new WaitForSeconds(delay);
            }
        }
        
        private void SpawnStar()
        {
            if (currentPattern == null)
            {
                // Pattern par défaut : aléatoire
                SpawnRandomStar();
                return;
            }
            
            switch (currentPattern.patternType)
            {
                case PatternType.Random:
                    SpawnRandomStar();
                    break;
                    
                case PatternType.Sequence:
                    SpawnSequenceStar();
                    break;
                    
                // Autres patterns pour plus tard
                default:
                    SpawnRandomStar();
                    break;
            }
        }
        
        private void SpawnRandomStar()
        {
            MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
            MemberType selected = members[Random.Range(0, members.Length)];
            
            OnStarSpawn?.Invoke(selected);
        }
        
        private void SpawnSequenceStar()
        {
            if (currentPattern.sequence == null || currentPattern.sequence.Length == 0)
            {
                SpawnRandomStar();
                return;
            }
            
            MemberType selected = currentPattern.sequence[sequenceIndex];
            sequenceIndex = (sequenceIndex + 1) % currentPattern.sequence.Length;
            
            OnStarSpawn?.Invoke(selected);
        }
        
        private float GetNextDelay()
        {
            float baseDelay = spawnInterval;
            
            if (currentPattern != null)
            {
                baseDelay = currentPattern.GetNextDelay();
            }
            
            // Appliquer le multiplicateur de vitesse (plus rapide = délai plus court)
            return baseDelay / speedMultiplier;
        }
        
        /// <summary>
        /// Force le spawn d'une étoile sur un membre spécifique
        /// </summary>
        public void ForceSpawnStar(MemberType member)
        {
            OnStarSpawn?.Invoke(member);
        }
        
        /// <summary>
        /// Réinitialise la séquence
        /// </summary>
        public void ResetSequence()
        {
            sequenceIndex = 0;
        }
    }
}
```

### 4.4 ProgressionManager.cs

```csharp
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using MariamJongle.Data;

namespace MariamJongle.Systems
{
    public class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance { get; private set; }
        
        [Header("=== DATABASE ===")]
        [SerializeField] private LevelDatabase levelDatabase;
        
        [Header("=== PROGRESSION ===")]
        [SerializeField] private int totalStars;
        [SerializeField] private int totalCauris;
        
        [Header("=== EVENTS ===")]
        public UnityEvent<int> OnStarsChanged;
        public UnityEvent<int> OnCaurisChanged;
        public UnityEvent<string, int> OnLevelCompleted;  // levelId, stars
        
        // Clés PlayerPrefs
        private const string PREF_TOTAL_STARS = "TotalStars";
        private const string PREF_TOTAL_CAURIS = "TotalCauris";
        private const string PREF_LEVEL_PREFIX = "Level_";
        private const string PREF_HIGHSCORE_PREFIX = "HighScore_";
        
        public int TotalStars => totalStars;
        public int TotalCauris => totalCauris;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            LoadProgress();
        }
        
        /// <summary>
        /// Charge la progression depuis PlayerPrefs
        /// </summary>
        private void LoadProgress()
        {
            totalStars = PlayerPrefs.GetInt(PREF_TOTAL_STARS, 0);
            totalCauris = PlayerPrefs.GetInt(PREF_TOTAL_CAURIS, 0);
        }
        
        /// <summary>
        /// Sauvegarde la progression
        /// </summary>
        private void SaveProgress()
        {
            PlayerPrefs.SetInt(PREF_TOTAL_STARS, totalStars);
            PlayerPrefs.SetInt(PREF_TOTAL_CAURIS, totalCauris);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Sauvegarde la progression d'un niveau
        /// </summary>
        public void SaveLevelProgress(string levelId, int stars, int score)
        {
            // Récupérer les étoiles précédentes
            int previousStars = GetLevelStars(levelId);
            
            // Ne sauvegarder que si c'est mieux
            if (stars > previousStars)
            {
                PlayerPrefs.SetInt(PREF_LEVEL_PREFIX + levelId, stars);
                
                // Mettre à jour le total d'étoiles
                totalStars += (stars - previousStars);
                OnStarsChanged?.Invoke(totalStars);
            }
            
            // Sauvegarder le high score
            int previousHighScore = GetLevelHighScore(levelId);
            if (score > previousHighScore)
            {
                PlayerPrefs.SetInt(PREF_HIGHSCORE_PREFIX + levelId, score);
            }
            
            SaveProgress();
            OnLevelCompleted?.Invoke(levelId, stars);
        }
        
        /// <summary>
        /// Retourne les étoiles d'un niveau
        /// </summary>
        public int GetLevelStars(string levelId)
        {
            return PlayerPrefs.GetInt(PREF_LEVEL_PREFIX + levelId, 0);
        }
        
        /// <summary>
        /// Retourne le high score d'un niveau
        /// </summary>
        public int GetLevelHighScore(string levelId)
        {
            return PlayerPrefs.GetInt(PREF_HIGHSCORE_PREFIX + levelId, 0);
        }
        
        /// <summary>
        /// Vérifie si un niveau est complété
        /// </summary>
        public bool IsLevelCompleted(string levelId)
        {
            return GetLevelStars(levelId) > 0;
        }
        
        /// <summary>
        /// Vérifie si un niveau est débloqué
        /// </summary>
        public bool IsLevelUnlocked(LevelData level)
        {
            if (level == null) return false;
            
            // Vérifier si le monde est débloqué
            if (!IsWorldUnlocked(level.worldIndex)) return false;
            
            // Premier niveau du monde toujours débloqué
            if (level.levelIndex == 1) return true;
            
            // Niveau précédent doit être complété
            string previousLevelId = $"{level.worldIndex}-{level.levelIndex - 1}";
            return IsLevelCompleted(previousLevelId);
        }
        
        /// <summary>
        /// Vérifie si un monde est débloqué
        /// </summary>
        public bool IsWorldUnlocked(int worldIndex)
        {
            return levelDatabase.IsWorldUnlocked(worldIndex, totalStars);
        }
        
        /// <summary>
        /// Ajoute des cauris
        /// </summary>
        public void AddCauris(int amount)
        {
            totalCauris += amount;
            SaveProgress();
            OnCaurisChanged?.Invoke(totalCauris);
        }
        
        /// <summary>
        /// Dépense des cauris (retourne false si pas assez)
        /// </summary>
        public bool SpendCauris(int amount)
        {
            if (totalCauris < amount) return false;
            
            totalCauris -= amount;
            SaveProgress();
            OnCaurisChanged?.Invoke(totalCauris);
            return true;
        }
        
        /// <summary>
        /// Retourne les étoiles totales d'un monde
        /// </summary>
        public int GetWorldStars(int worldIndex)
        {
            int stars = 0;
            List<LevelData> levels = levelDatabase.GetLevelsForWorld(worldIndex);
            
            foreach (var level in levels)
            {
                stars += GetLevelStars(level.levelId);
            }
            
            return stars;
        }
        
        /// <summary>
        /// Réinitialise toute la progression (DEBUG)
        /// </summary>
        [ContextMenu("Reset All Progress")]
        public void ResetAllProgress()
        {
            PlayerPrefs.DeleteAll();
            totalStars = 0;
            totalCauris = 0;
            OnStarsChanged?.Invoke(totalStars);
            OnCaurisChanged?.Invoke(totalCauris);
            Debug.Log("All progress reset!");
        }
    }
}
```

---

## 5. DONNÉES DES 5 NIVEAUX

### 5.1 Niveau 1-1 : Plateau (Tutoriel)

```yaml
# Configuration pour Level_1_1_Plateau.asset

Identification:
  levelId: "1-1"
  levelName: "Plateau"
  locationName: "Quartier Plateau"
  description: "Bienvenue à Abidjan ! Apprends les bases du jonglage."
  worldIndex: 1
  levelIndex: 1

Objectif:
  type: Score
  targetScore: 1000
  star1Threshold: 1000
  star2Threshold: 1500
  star3Threshold: 2000
  displayText: "Score: 1,000 pts"

Difficulté:
  baseSpeedMultiplier: 0.8  # Plus lent que la normale
  speedType: Constant
  starSpawnInterval: 4.0    # Étoiles lentes

Pattern:
  patternType: Random
  baseInterval: 4.0
  starDuration: 5.0

Contraintes:
  piedEnabled: true
  teteEnabled: true
  epauleEnabled: true

Récompenses:
  baseCaurisReward: 20
  caurisPerStar: 10
```

### 5.2 Niveau 1-2 : Adjamé

```yaml
# Configuration pour Level_1_2_Adjame.asset

Identification:
  levelId: "1-2"
  levelName: "Adjamé"
  locationName: "Marché d'Adjamé"
  description: "Le marché s'anime ! La vitesse augmente légèrement."
  worldIndex: 1
  levelIndex: 2

Objectif:
  type: Score
  targetScore: 1500
  star1Threshold: 1500
  star2Threshold: 2000
  star3Threshold: 3000
  displayText: "Score: 1,500 pts"

Difficulté:
  baseSpeedMultiplier: 0.9
  speedType: Constant
  starSpawnInterval: 3.5

Pattern:
  patternType: Random
  baseInterval: 3.5
  starDuration: 4.5

Contraintes:
  piedEnabled: true
  teteEnabled: true
  epauleEnabled: true

Récompenses:
  baseCaurisReward: 25
  caurisPerStar: 10
```

### 5.3 Niveau 1-3 : Treichville

```yaml
# Configuration pour Level_1_3_Treichville.asset

Identification:
  levelId: "1-3"
  levelName: "Treichville"
  locationName: "Quartier Treichville"
  description: "Tiens bon dans le quartier ! Premier objectif de survie."
  worldIndex: 1
  levelIndex: 3

Objectif:
  type: Survival
  targetTime: 45  # secondes
  star1Threshold: 45
  star2Threshold: 60
  star3Threshold: 75
  displayText: "Survie: 45 secondes"

Difficulté:
  baseSpeedMultiplier: 1.0  # Vitesse normale
  speedType: Constant
  starSpawnInterval: 3.0

Pattern:
  patternType: Random
  baseInterval: 3.0
  starDuration: 4.0

Contraintes:
  piedEnabled: true
  teteEnabled: true
  epauleEnabled: true

Récompenses:
  baseCaurisReward: 30
  caurisPerStar: 10
```

### 5.4 Niveau 1-4 : Marcory (Repos)

```yaml
# Configuration pour Level_1_4_Marcory.asset

Identification:
  levelId: "1-4"
  levelName: "Marcory"
  locationName: "Zone 4, Marcory"
  description: "Respire un peu... Niveau de repos avec pattern séquence."
  worldIndex: 1
  levelIndex: 4

Objectif:
  type: Score
  targetScore: 1200
  star1Threshold: 1200
  star2Threshold: 1800
  star3Threshold: 2500
  displayText: "Score: 1,200 pts"

Difficulté:
  baseSpeedMultiplier: 0.85  # Plus facile
  speedType: Constant
  starSpawnInterval: 3.5

Pattern:
  patternType: Sequence
  sequence: [Pied, Tete, Epaule]
  baseInterval: 3.5
  starDuration: 5.0

Contraintes:
  piedEnabled: true
  teteEnabled: true
  epauleEnabled: true

Récompenses:
  baseCaurisReward: 25
  caurisPerStar: 10

Note: "Niveau de repos - difficulté réduite intentionnellement"
```

### 5.5 Niveau 1-5 : Cocody

```yaml
# Configuration pour Level_1_5_Cocody.asset

Identification:
  levelId: "1-5"
  levelName: "Cocody"
  locationName: "Quartier Cocody"
  description: "Attrape les étoiles pour des combos ! Introduction au système de combo."
  worldIndex: 1
  levelIndex: 5

Objectif:
  type: Combo
  targetStars: 10
  star1Threshold: 10
  star2Threshold: 15
  star3Threshold: 20
  displayText: "Collecte: 10 étoiles"

Difficulté:
  baseSpeedMultiplier: 1.0
  speedType: Constant
  starSpawnInterval: 2.5  # Plus d'étoiles

Pattern:
  patternType: Sequence
  sequence: [Pied, Tete, Epaule, Pied, Tete]
  baseInterval: 2.5
  starDuration: 4.0

Contraintes:
  piedEnabled: true
  teteEnabled: true
  epauleEnabled: true

Récompenses:
  baseCaurisReward: 35
  caurisPerStar: 15

Note: "Premier niveau avec objectif Combo - enseigne l'importance des étoiles"
```

---

## 6. CONFIGURATION UNITY

### 6.1 Création des assets dans l'éditeur

```
ÉTAPE 1: Créer les scripts
─────────────────────────
1. Créer les fichiers .cs dans Assets/_Project/Scripts/Data/
2. Créer les fichiers .cs dans Assets/_Project/Scripts/Systems/
3. Attendre la compilation Unity

ÉTAPE 2: Créer les dossiers
───────────────────────────
Assets/_Project/ScriptableObjects/
├── Levels/World1/
├── Objectives/
├── Patterns/
├── Characters/
├── Equipment/Shoes/
├── Equipment/Balls/
└── Environments/

ÉTAPE 3: Créer les Patterns
───────────────────────────
1. Clic droit > Create > MariamJongle > Patterns > Star Pattern
2. Créer "Pattern_Random.asset"
   - patternId: "PATTERN_RANDOM"
   - patternType: Random
   - baseInterval: 3
   - starDuration: 4
   
3. Créer "Pattern_Sequence.asset"
   - patternId: "PATTERN_SEQUENCE"
   - patternType: Sequence
   - sequence: [Pied, Tete, Epaule]
   - baseInterval: 3

ÉTAPE 4: Créer les Objectifs
────────────────────────────
1. Créer 5 ScoreObjective pour les niveaux Score
2. Créer 1 SurvivalObjective pour niveau 1-3
3. Créer 1 ComboObjective pour niveau 1-5
   (Voir section 5 pour les valeurs)

ÉTAPE 5: Créer l'environnement Abidjan
──────────────────────────────────────
1. Create > MariamJongle > Environments > Environment
2. Nommer "Environment_Abidjan.asset"
   - environmentId: "ENV_ABIDJAN"
   - displayName: "Abidjan"
   - worldIndex: 1
   - difficultyModifier: 1.0

ÉTAPE 6: Créer les 5 niveaux
────────────────────────────
1. Create > MariamJongle > Levels > Level Data
2. Créer Level_1_1_Plateau.asset
3. Créer Level_1_2_Adjame.asset
4. Créer Level_1_3_Treichville.asset
5. Créer Level_1_4_Marcory.asset
6. Créer Level_1_5_Cocody.asset
   (Utiliser les valeurs de la section 5)

ÉTAPE 7: Créer la base de données
─────────────────────────────────
1. Create > MariamJongle > Database > Level Database
2. Nommer "LevelDatabase.asset"
3. Glisser les 5 niveaux dans la liste
4. Clic droit > Auto-populate (optionnel)

ÉTAPE 8: Configurer la scène Gameplay
─────────────────────────────────────
1. Créer un GameObject "LevelManager"
   - Ajouter le composant LevelManager
   - Assigner LevelDatabase
   
2. Créer un GameObject "ObjectiveTracker"
   - Ajouter le composant ObjectiveTracker
   
3. Créer un GameObject "StarPatternController"
   - Ajouter le composant StarPatternController
   
4. Créer un GameObject "ProgressionManager"
   - Ajouter le composant ProgressionManager
   - Assigner LevelDatabase
```

### 6.2 Équipement de base

```
MARIAM (Personnage par défaut)
──────────────────────────────
Create > MariamJongle > Characters > Character
- characterId: "CHAR_MARIAM"
- displayName: "Mariam"
- title: "La Griotte"
- isUnlockedByDefault: true
- piedSpeedMod: 1.0
- teteSpeedMod: 1.0
- epauleSpeedMod: 1.0
- comboMultiplier: 1.1

TONG BASIQUE (Chaussure par défaut)
───────────────────────────────────
Create > MariamJongle > Equipment > Shoe
- shoeId: "SHOE_TONG_BASIC"
- displayName: "Tong basique"
- isUnlockedByDefault: true
- piedSpeedMod: 0
- allBarsSpeedMod: 0
- scoreMultiplier: 1.0

BALLE CHIFFON (Balle par défaut)
────────────────────────────────
Create > MariamJongle > Equipment > Ball
- ballId: "BALL_CLOTH"
- displayName: "Balle chiffon"
- isUnlockedByDefault: true
- gravityMultiplier: 0.5
- bounceMultiplier: 0.8
- barsSpeedMod: -0.2
```

---

## 7. TESTS ET VALIDATION

### 7.1 Checklist de test par niveau

```
NIVEAU 1-1 : PLATEAU
□ Le niveau se charge correctement
□ Objectif affiché: "Score: 1,000 pts"
□ Barres descendent à vitesse 0.8x
□ Étoiles apparaissent aléatoirement
□ Score s'incrémente à chaque tap
□ Victoire à 1000+ points
□ 1 étoile à 1000, 2 à 1500, 3 à 2000
□ Cauris attribués: 20 + (10 × étoiles)
□ Niveau 1-2 débloqué après victoire

NIVEAU 1-2 : ADJAMÉ
□ Nécessite complétion de 1-1
□ Objectif: 1500 pts
□ Vitesse: 0.9x (légèrement plus rapide)
□ Pattern toujours aléatoire

NIVEAU 1-3 : TREICHVILLE
□ Objectif: Survie 45 secondes
□ Timer affiché et compte
□ Victoire automatique à 45s
□ Vitesse: 1.0x (normale)
□ Game over si barre vide

NIVEAU 1-4 : MARCORY
□ Niveau de "repos"
□ Vitesse: 0.85x (plus lent)
□ Pattern: Séquence (Pied→Tête→Épaule)
□ Étoiles suivent l'ordre

NIVEAU 1-5 : COCODY
□ Objectif: 10 étoiles collectées
□ Compteur d'étoiles affiché
□ Pattern: Séquence
□ Combo bonus pour étoiles consécutives
□ Victoire à 10+ étoiles
```

### 7.2 Test de régression

```csharp
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using MariamJongle.Data;

public class LevelTests
{
    [MenuItem("MariamJongle/Tests/Validate All Levels")]
    public static void ValidateAllLevels()
    {
        string[] guids = AssetDatabase.FindAssets("t:LevelData");
        int errors = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            
            if (level == null) continue;
            
            // Vérifier l'ID
            if (string.IsNullOrEmpty(level.levelId))
            {
                Debug.LogError($"Level {level.name} has no ID!");
                errors++;
            }
            
            // Vérifier l'objectif
            if (level.objective == null)
            {
                Debug.LogError($"Level {level.levelId} has no objective!");
                errors++;
            }
            
            // Vérifier les seuils d'étoiles
            if (level.objective != null)
            {
                if (level.objective.star2Threshold < level.objective.star1Threshold)
                {
                    Debug.LogError($"Level {level.levelId}: star2 < star1!");
                    errors++;
                }
                if (level.objective.star3Threshold < level.objective.star2Threshold)
                {
                    Debug.LogError($"Level {level.levelId}: star3 < star2!");
                    errors++;
                }
            }
            
            // Vérifier le pattern
            if (level.starPattern == null)
            {
                Debug.LogWarning($"Level {level.levelId} has no star pattern (will use default)");
            }
        }
        
        if (errors == 0)
        {
            Debug.Log($"✓ All {guids.Length} levels validated successfully!");
        }
        else
        {
            Debug.LogError($"✗ {errors} errors found in levels!");
        }
    }
    
    [MenuItem("MariamJongle/Tests/Test Level 1-1")]
    public static void TestLevel1_1()
    {
        LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(
            "Assets/_Project/ScriptableObjects/Levels/World1/Level_1_1_Plateau.asset");
        
        if (level == null)
        {
            Debug.LogError("Level 1-1 not found!");
            return;
        }
        
        Debug.Log($"Testing Level: {level.levelId} - {level.levelName}");
        Debug.Log($"Objective: {level.objective.GetObjectiveText()}");
        Debug.Log($"Speed: {level.baseSpeedMultiplier}x");
        Debug.Log($"Difficulty: {level.CalculateDifficulty():F2}");
        
        // Simuler un GameplayState
        GameplayState state = new GameplayState();
        state.currentScore = 1500;
        
        Debug.Log($"With score 1500:");
        Debug.Log($"  - Completed: {level.objective.IsCompleted(state)}");
        Debug.Log($"  - Progress: {level.objective.GetProgress(state):P0}");
        Debug.Log($"  - Stars: {level.objective.CalculateStars(state)}");
    }
}
#endif
```

---

## 📋 RÉSUMÉ D'IMPLÉMENTATION

### Fichiers à créer

| Type | Nombre | Fichiers |
|------|--------|----------|
| Scripts Data | 10 | LevelData, LevelObjective, Score/Survival/ComboObjective, StarPatternData, GameplayState, CharacterData, ShoeData, BallData, EnvironmentData, LevelDatabase |
| Scripts Systems | 4 | LevelManager, ObjectiveTracker, StarPatternController, ProgressionManager |
| ScriptableObjects | 15 | 5 niveaux, 3 objectifs, 2 patterns, 1 personnage, 2 chaussures, 1 balle, 1 environnement |

### Ordre d'implémentation recommandé

```
1. Créer tous les scripts Data (10 fichiers)
2. Compiler et vérifier les erreurs
3. Créer les ScriptableObjects de base (patterns, environnement)
4. Créer les objectifs
5. Créer les 5 niveaux
6. Créer la LevelDatabase
7. Créer les scripts Systems (4 fichiers)
8. Configurer la scène
9. Tester chaque niveau
```

### Intégration avec le jeu existant

```
Ce système s'intègre avec:
├── BarSystem → Reçoit speedMultiplier de LevelManager
├── StarSystem → Reçoit pattern de StarPatternController
├── ScoreSystem → Utilise GameplayState
├── ComboSystem → Utilise GameplayState
├── UIManager → Écoute ObjectiveTracker
└── GameplayController → Orchestre tout via LevelManager
```

---

**FIN DU DOCUMENT D'IMPLÉMENTATION NIVEAUX 1-5**
