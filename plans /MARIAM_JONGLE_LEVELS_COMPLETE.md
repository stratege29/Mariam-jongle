# 🎮 MARIAM JONGLE - Système de Niveaux et Difficulté Complet

> **Document de référence pour l'implémentation Unity 6**
> Version: 2.0
> Ce document contient TOUTE la logique des niveaux, difficultés et équipements.

---

## 📋 TABLE DES MATIÈRES

1. [Vue d'ensemble du système](#1-vue-densemble-du-système)
2. [Les 7 couches de variété](#2-les-7-couches-de-variété)
3. [Personnages jouables](#3-personnages-jouables)
4. [Système de chaussures](#4-système-de-chaussures)
5. [Système de balles](#5-système-de-balles)
6. [Environnements et effets](#6-environnements-et-effets)
7. [Types d'objectifs](#7-types-dobjectifs)
8. [Patterns de rythme](#8-patterns-de-rythme)
9. [Éléments spéciaux](#9-éléments-spéciaux)
10. [Modificateurs de niveau](#10-modificateurs-de-niveau)
11. [Système de Boss](#11-système-de-boss)
12. [Structure des 6 mondes](#12-structure-des-6-mondes)
13. [Détail de tous les niveaux](#13-détail-de-tous-les-niveaux)
14. [Courbe de difficulté](#14-courbe-de-difficulté)
15. [Système de scoring](#15-système-de-scoring)
16. [Économie et déblocage](#16-économie-et-déblocage)
17. [ScriptableObjects C#](#17-scriptableobjects-c)
18. [Scripts d'implémentation](#18-scripts-dimplémentation)

---

## 1. VUE D'ENSEMBLE DU SYSTÈME

### 1.1 Architecture anti-monotonie

Le jeu utilise 7 couches de variété superposées pour garantir que chaque niveau soit unique :

```
COUCHE 7: Événements saisonniers ──────────────────────────────┐
COUCHE 6: Boss uniques ─────────────────────────────────────┐  │
COUCHE 5: Modificateurs de niveau ───────────────────────┐  │  │
COUCHE 4: Éléments spéciaux ──────────────────────────┐  │  │  │
COUCHE 3: Patterns de rythme ──────────────────────┐  │  │  │  │
COUCHE 2: Types d'objectifs ────────────────────┐  │  │  │  │  │
COUCHE 1: Vitesse de base ───────────────────┐  │  │  │  │  │  │
                                             │  │  │  │  │  │  │
                                             ▼  ▼  ▼  ▼  ▼  ▼  ▼
                                         ┌─────────────────────┐
                                         │   NIVEAU UNIQUE     │
                                         └─────────────────────┘
```

### 1.2 Structure globale

```
MARIAM JONGLE
│
├── 6 MONDES (au lancement)
│   ├── Monde 1: Abidjan (16 niveaux)
│   ├── Monde 2: Yamoussoukro (16 niveaux)
│   ├── Monde 3: Bouaké (16 niveaux)
│   ├── Monde 4: Korhogo (16 niveaux)
│   ├── Monde 5: Man (16 niveaux)
│   └── Monde 6: San Pedro (16 niveaux)
│
├── 3 PERSONNAGES
│   ├── Mariam (équilibrée)
│   ├── Hassan (spécialiste PIED)
│   └── Benjamin (spécialiste étoiles)
│
├── 14+ CHAUSSURES
│   ├── Nu-pieds (2 variantes)
│   ├── Tong (3 variantes)
│   ├── Lèkè (3 variantes)
│   ├── Tennis (3 variantes)
│   └── Magre (3 variantes)
│
├── 12+ BALLES
│   ├── Chiffon, Orange, Coco, Quartier
│   ├── Tennis, Feu, Glace
│   └── Étoile, Diamant, Masque
│
└── 96 NIVEAUX TOTAL (6 × 16)
```

### 1.3 Formule de difficulté globale

```csharp
// Calcul de la difficulté finale d'un niveau
float CalculateDifficulty(LevelData level, CharacterData character, 
                          ShoeData shoes, BallData ball, EnvironmentData env)
{
    float baseDifficulty = level.baseDifficulty;
    
    // Modificateurs du personnage
    baseDifficulty *= character.difficultyModifier;
    
    // Modificateurs des chaussures (réduisent ou augmentent)
    baseDifficulty *= (1f - shoes.allBarsSpeedModifier);
    
    // Modificateurs de la balle
    baseDifficulty *= ball.gravityMultiplier;
    
    // Modificateurs d'environnement
    baseDifficulty *= env.difficultyModifier;
    
    // Modificateurs du niveau
    foreach (var modifier in level.modifiers)
    {
        baseDifficulty *= modifier.difficultyMultiplier;
    }
    
    return baseDifficulty;
}
```

---

## 2. LES 7 COUCHES DE VARIÉTÉ

### 2.1 COUCHE 1 : Types de vitesse

| ID | Type | Description | Courbe | Usage |
|----|------|-------------|--------|-------|
| `SPEED_CONSTANT` | Constante | Toutes barres même vitesse | `────────` | Tutoriel, zen |
| `SPEED_STAGGERED` | Décalée | Chaque barre vitesse différente | `─╱─╲─╱─` | Stratégique |
| `SPEED_WAVE` | Vagues | Accélère puis ralentit | `╱╲╱╲╱╲` | Respiration |
| `SPEED_BURST` | Soudaine | Calme puis explosion | `───████` | Adrénaline |
| `SPEED_PROGRESSIVE` | Progressive | Commence lent, finit rapide | `╱╱╱╱╱╱` | Escalade |
| `SPEED_INVERSE` | Inversée | Commence rapide, ralentit | `╲╲╲╲╲╲` | Récompense |

### 2.2 COUCHE 2 : Types d'objectifs

| ID | Type | Description | Condition victoire |
|----|------|-------------|-------------------|
| `OBJ_SCORE` | Score | Atteindre X points | `score >= targetScore` |
| `OBJ_SURVIVAL` | Survie | Tenir X secondes | `time >= targetTime` |
| `OBJ_COMBO` | Combo | Attraper X étoiles | `starsCollected >= targetStars` |
| `OBJ_MEMBER` | Membre | X jongles d'un membre | `memberTaps[member] >= target` |
| `OBJ_PERFECT` | Parfait | X taps parfaits | `perfectTaps >= targetPerfects` |
| `OBJ_FLAWLESS` | Sans faute | 0 étoile ratée | `missedStars == 0 && score >= minScore` |
| `OBJ_COUNTDOWN` | Compte à rebours | Score avant timer | `score >= target && time < limit` |
| `OBJ_QUOTA` | Quota | X de chaque membre | `allMemberTaps >= quota` |
| `OBJ_CRESCENDO` | Croissant | Combos croissants | `comboSequence.IsValid()` |
| `OBJ_MYSTERY` | Mystère | Objectif caché | Révélé à 50% |

### 2.3 COUCHE 3 : Patterns de rythme

| ID | Pattern | Description | Séquence |
|----|---------|-------------|----------|
| `PATTERN_RANDOM` | Aléatoire | N'importe où/quand | `⭐...⭐..⭐....⭐` |
| `PATTERN_SEQUENCE` | Séquence | Pied→Tête→Épaule→Bonus | `🦶→🗣️→💪→⭐` |
| `PATTERN_DOUBLE` | Double | 2 étoiles simultanées | `🦶⭐ + 💪⭐` |
| `PATTERN_TRIPLE` | Triple | 3 étoiles simultanées | `🦶⭐ + 🗣️⭐ + 💪⭐` |
| `PATTERN_BURST` | Rafale | Beaucoup d'étoiles rapides | `⭐⭐⭐⭐⭐` |
| `PATTERN_SILENCE` | Silence | Longue pause puis explosion | `.........⭐⭐⭐⭐` |
| `PATTERN_PINGPONG` | Ping-pong | Alterne 2 boutons | `🦶⭐→💪⭐→🦶⭐→💪⭐` |
| `PATTERN_STAIRS` | Escalier | Monte puis descend | `🦶→🗣️→💪→🗣️→🦶` |

### 2.4 COUCHE 4 : Éléments spéciaux

| ID | Élément | Monde intro | Effet |
|----|---------|-------------|-------|
| `ELEM_STAR` | ⭐ Étoile normale | 1 | +1 combo |
| `ELEM_GOLD_STAR` | 🌟 Étoile dorée | 2 | +3 combo, rare |
| `ELEM_SHOOTING_STAR` | 💫 Étoile filante | 2 | Passe vite, +5 combo |
| `ELEM_FREEZE` | ❄️ Gel | 3 | Freeze une barre 3 sec |
| `ELEM_FIRE` | 🔥 Feu | 3 | Barre brûle 2x plus vite |
| `ELEM_GHOST` | 👻 Fantôme | 4 | Barre invisible 2 sec |
| `ELEM_SWAP` | 🔀 Swap | 4 | Échange 2 barres |
| `ELEM_LIGHTNING` | ⚡ Éclair | 5 | Toutes barres accélèrent 3 sec |
| `ELEM_DIAMOND` | 💎 Diamant | 5 | Remplit toutes les barres |
| `ELEM_VORTEX` | 🌀 Vortex | 6 | Étoiles tournent entre boutons |
| `ELEM_MASK` | 🎭 Masque | 6 | Cache quel membre a l'étoile |

### 2.5 COUCHE 5 : Modificateurs de niveau

| ID | Modificateur | Effet | Difficulté |
|----|--------------|-------|------------|
| `MOD_MIRROR` | 🪞 Miroir | Boutons inversés (Pied↔Épaule) | +30% |
| `MOD_NIGHT` | 🌙 Nuit | Écran sombre | +15% |
| `MOD_SHAKE` | 📳 Tremblement | L'écran bouge | +20% |
| `MOD_SILENCE` | 🔇 Silence | Pas de musique | +25% |
| `MOD_BLIND` | 🙈 Aveugle | Barres cachées 50% du temps | +40% |
| `MOD_MONO` | 1️⃣ Mono | Un seul bouton actif à la fois | +10% |
| `MOD_RUSH` | 💨 Rush | Que des étoiles, pas de pause | +35% |
| `MOD_ZEN` | 🧘 Zen | Pas de game over | -50% |
| `MOD_HARDCORE` | 💀 Hardcore | 1 erreur = game over | +100% |
| `MOD_RANDOM` | 🎲 Chance | Effets aléatoires toutes les 10 sec | +25% |

### 2.6 COUCHE 6 : Boss

Voir section 11 pour les détails complets.

### 2.7 COUCHE 7 : Événements

| Type | Fréquence | Contenu |
|------|-----------|---------|
| Défi quotidien | Chaque jour | 1 niveau unique |
| Tournoi hebdo | Chaque semaine | Classement mondial |
| Festival mensuel | Chaque mois | 10 niveaux thématiques |
| Événement saisonnier | 4x/an | Nouveau monde temporaire |

---

## 3. PERSONNAGES JOUABLES

### 3.1 Tableau des personnages

| ID | Nom | Description | PIED | TÊTE | ÉPAULE | Bonus passif |
|----|-----|-------------|------|------|--------|--------------|
| `CHAR_MARIAM` | Mariam | La Griotte | 1.0x | 1.0x | 1.0x | Combo +10% durée |
| `CHAR_HASSAN` | Hassan | Le Footeux | 0.8x | 1.1x | 1.1x | PIED +5 pts/tap |
| `CHAR_BENJAMIN` | Benjamin | Le Showman | 1.1x | 0.95x | 0.95x | Étoiles +15% fréquence |

### 3.2 Données des personnages

```csharp
// Mariam - Équilibrée
CharacterData mariam = new CharacterData
{
    id = "CHAR_MARIAM",
    displayName = "Mariam",
    title = "La Griotte",
    description = "Équilibrée et polyvalente. Parfaite pour apprendre.",
    
    piedBarSpeedMod = 1.0f,
    teteBarSpeedMod = 1.0f,
    epauleBarSpeedMod = 1.0f,
    
    comboMultiplier = 1.1f,      // Combo dure 10% plus longtemps
    starFrequencyBonus = 0f,
    scoreBonus = 0f,
    
    unlockCondition = UnlockCondition.Default,
    caurisCost = 0,
    
    voiceClips = new VoiceClips
    {
        clutch = new[] { "Ayooo!", "C'est chaud!" },
        combo5 = new[] { "On est ensemble!" },
        combo10 = new[] { "C'est le feu!" },
        gameOver = new[] { "Aïe aïe aïe..." }
    }
};

// Hassan - Spécialiste PIED
CharacterData hassan = new CharacterData
{
    id = "CHAR_HASSAN",
    displayName = "Hassan",
    title = "Le Footeux",
    description = "Expert du pied. Sa barre PIED est plus lente mais les autres plus rapides.",
    
    piedBarSpeedMod = 0.8f,     // 20% plus lent
    teteBarSpeedMod = 1.1f,    // 10% plus rapide
    epauleBarSpeedMod = 1.1f,  // 10% plus rapide
    
    comboMultiplier = 1.0f,
    starFrequencyBonus = 0f,
    scoreBonus = 0f,
    piedBonusPoints = 5,       // +5 points par tap PIED
    
    unlockCondition = UnlockCondition.WorldComplete,
    unlockRequirement = "world_1",
    caurisCost = 0,
    
    voiceClips = new VoiceClips
    {
        clutch = new[] { "Drogba!", "Goal!" },
        combo5 = new[] { "C'est technique!" },
        combo10 = new[] { "Ballon d'or!" },
        gameOver = new[] { "Carton rouge..." }
    }
};

// Benjamin - Spécialiste étoiles
CharacterData benjamin = new CharacterData
{
    id = "CHAR_BENJAMIN",
    displayName = "Benjamin",
    title = "Le Showman",
    description = "Plus d'étoiles apparaissent mais le PIED est plus rapide.",
    
    piedBarSpeedMod = 1.1f,    // 10% plus rapide
    teteBarSpeedMod = 0.95f,   // 5% plus lent
    epauleBarSpeedMod = 0.95f, // 5% plus lent
    
    comboMultiplier = 1.0f,
    starFrequencyBonus = 0.15f, // 15% plus d'étoiles
    scoreBonus = 0f,
    
    unlockCondition = UnlockCondition.WorldComplete,
    unlockRequirement = "world_2",
    alternativeUnlock = UnlockCondition.Purchase,
    caurisCost = 500,
    
    voiceClips = new VoiceClips
    {
        clutch = new[] { "Woooow!", "Regardez ça!" },
        combo5 = new[] { "C'est show!" },
        combo10 = new[] { "Je suis le boss!" },
        gameOver = new[] { "Pas possible..." }
    }
};
```

---

## 4. SYSTÈME DE CHAUSSURES

### 4.1 Types de chaussures

| Type | Catégorie | Philosophie |
|------|-----------|-------------|
| 🦶 Nu-pieds | Tradition | Risque/Récompense |
| 🩴 Tong | Décontracté | Équilibré |
| 👟 Lèkè | Quartier | Polyvalent |
| 🎾 Tennis | Sport | Précision |
| 👠 Magre | Élégance | Style unique |

### 4.2 Tableau complet des chaussures

| ID | Nom | Type | Rareté | PIED | Global | Bonus | Prix |
|----|-----|------|--------|------|--------|-------|------|
| `SHOE_BAREFOOT_BASIC` | Nu-pieds classique | 🦶 | ⭐ | -15% | - | Score x1.3 | 0 |
| `SHOE_BAREFOOT_GRIOT` | Nu-pieds du griot | 🦶 | ⭐⭐⭐⭐ | -20% | - | Score x1.5, Combo +2 | 1500 |
| `SHOE_TONG_BASIC` | Tong basique | 🩴 | ⭐ | 0% | - | - | 0 |
| `SHOE_TONG_ABIDJAN` | Tong Abidjan | 🩴 | ⭐⭐ | 0% | Perfect +10% | +50 cauris/partie | 300 |
| `SHOE_TONG_VIP` | Tong VIP | 🩴 | ⭐⭐⭐ | +5% | Perfect +20% | Étoiles dorées +15% | 800 |
| `SHOE_LEKE_BASIC` | Lèkè classique | 👟 | ⭐ | -10% | All -5% | - | 100 |
| `SHOE_LEKE_MARKET` | Lèkè du marché | 👟 | ⭐⭐ | -10% | All -10% | Cauris +20% | 400 |
| `SHOE_LEKE_CHAMPION` | Lèkè champion | 👟 | ⭐⭐⭐ | -15% | All -15% | Clutch = x3 pts | 1000 |
| `SHOE_TENNIS_BASIC` | Tennis basique | 🎾 | ⭐ | +10% | Perfect +15% | - | 200 |
| `SHOE_TENNIS_PRO` | Tennis pro | 🎾 | ⭐⭐ | +5% | Perfect +25% | Parfait = +20 pts | 600 |
| `SHOE_TENNIS_DROGBA` | Tennis Drogba | 🎾 | ⭐⭐⭐⭐ | 0% | Perfect +30% | PIED parfait = étoile | 2000 |
| `SHOE_MAGRE_BASIC` | Magre classique | 👠 | ⭐⭐ | +20% | - | Style pts +50% | 350 |
| `SHOE_MAGRE_GOLD` | Magre dorée | 👠 | ⭐⭐⭐ | +15% | ÉPAULE -10% | Score x1.2 | 900 |
| `SHOE_MAGRE_QUEEN` | Magre de la reine | 👠 | ⭐⭐⭐⭐ | +10% | ÉPAULE -20% | Combo survit au CLUTCH | 2500 |

### 4.3 Structure de données des chaussures

```csharp
[CreateAssetMenu(fileName = "Shoe", menuName = "MariamJongle/Equipment/Shoe")]
public class ShoeData : ScriptableObject
{
    [Header("Identification")]
    public string id;
    public string displayName;
    public string description;
    public ShoeType shoeType;
    public Rarity rarity;
    public Sprite icon;
    public GameObject visualPrefab;
    
    [Header("Prix et déblocage")]
    public int caurisCost;
    public UnlockCondition unlockCondition;
    public string unlockRequirement;
    
    [Header("Modificateurs de vitesse des barres")]
    [Range(-0.5f, 0.5f)]
    public float piedBarSpeedMod;      // -0.2 = 20% plus lent
    
    [Range(-0.5f, 0.5f)]
    public float teteBarSpeedMod;
    
    [Range(-0.5f, 0.5f)]
    public float epauleBarSpeedMod;
    
    [Range(-0.5f, 0.5f)]
    public float allBarsSpeedMod;      // S'applique à toutes
    
    [Header("Modificateurs de gameplay")]
    [Range(0f, 0.5f)]
    public float perfectZoneMod;       // +0.2 = zone 20% plus grande
    
    [Range(1f, 2f)]
    public float scoreMultiplier;
    
    [Range(0f, 0.5f)]
    public float caurisBonus;
    
    [Header("Bonus spéciaux")]
    public ShoeSpecialBonus specialBonus;
    public float specialBonusValue;
}

public enum ShoeType
{
    Barefoot,    // Nu-pieds
    Tong,        // Tong
    Leke,        // Lèkè
    Tennis,      // Tennis
    Magre        // Magre (talons)
}

public enum ShoeSpecialBonus
{
    None,
    ComboExtend,         // Combo dure plus longtemps
    ClutchMultiplier,    // Points multipliés sur clutch
    PerfectBonus,        // Bonus points sur parfait
    GoldStarChance,      // Plus d'étoiles dorées
    CaurisPerGame,       // Cauris bonus par partie
    ComboSurviveClutch,  // Combo ne se casse pas sur clutch
    PerfectSpawnsStar    // Parfait fait apparaître étoile
}
```

---

## 5. SYSTÈME DE BALLES

### 5.1 Tableau complet des balles

| ID | Nom | Gravité | Rebond | Taille | Effet spécial | Rareté | Prix |
|----|-----|---------|--------|--------|---------------|--------|------|
| `BALL_CLOTH` | 🟤 Chiffon | 0.5x | Bas | 1.2x | Barres -20% vitesse | ⭐ | 0 |
| `BALL_ORANGE` | 🟠 Orange | 0.8x | Moyen | 1.0x | Parfait = bonus jus | ⭐ | 0 |
| `BALL_COCONUT` | 🥥 Noix de coco | 1.5x | Très haut | 1.2x | Rebond auto si CLUTCH | ⭐⭐ | 250 |
| `BALL_QUARTIER` | ⚽ Ballon quartier | 1.0x | Haut | 1.0x | Score +15% | ⭐ | 150 |
| `BALL_ELEPHANTS` | ⚽ Ballon Éléphants | 1.0x | Très haut | 1.0x | PIED = +30 pts | ⭐⭐⭐ | 700 |
| `BALL_TENNIS` | 🎾 Tennis | 1.2x | Très haut | 0.8x | Zone parfait x2 | ⭐⭐ | 400 |
| `BALL_TENNIS_GOLD` | 🎾 Tennis dorée | 1.3x | Très haut | 0.8x | Parfait consécutif = combo | ⭐⭐⭐ | 1000 |
| `BALL_FIRE` | 🔥 Balle de feu | 1.0x→2.0x | Moyen | 1.0x | Accélère, score x2 | ⭐⭐⭐ | 1200 |
| `BALL_ICE` | ❄️ Balle de glace | 0.7x | Bas | 1.0x | Freeze aléatoire (aide) | ⭐⭐⭐ | 1000 |
| `BALL_STAR` | 🌟 Balle étoile | 0.9x | Haut | 1.0x | +50% étoiles | ⭐⭐⭐⭐ | 1800 |
| `BALL_DIAMOND` | 💎 Balle diamant | 1.0x | Parfait | 1.0x | Tout bonus +25% | ⭐⭐⭐⭐⭐ | 3000 |
| `BALL_MASK` | 🎭 Balle masque | Variable | Variable | Variable | Change toutes les 30s | ⭐⭐⭐⭐ | 2000 |

### 5.2 Structure de données des balles

```csharp
[CreateAssetMenu(fileName = "Ball", menuName = "MariamJongle/Equipment/Ball")]
public class BallData : ScriptableObject
{
    [Header("Identification")]
    public string id;
    public string displayName;
    public string description;
    public Rarity rarity;
    public Sprite icon;
    public GameObject prefab;
    public Material ballMaterial;
    
    [Header("Prix et déblocage")]
    public int caurisCost;
    public UnlockCondition unlockCondition;
    public string unlockRequirement;
    
    [Header("Physique")]
    [Range(0.3f, 2.5f)]
    public float gravityMultiplier = 1f;
    
    [Range(0.5f, 2f)]
    public float bounceMultiplier = 1f;
    
    [Range(0.5f, 1.5f)]
    public float sizeMultiplier = 1f;
    
    [Header("Gameplay")]
    [Range(-0.3f, 0.3f)]
    public float barsSpeedMod;          // Affecte toutes les barres
    
    [Range(0f, 1f)]
    public float starFrequencyBonus;
    
    [Range(1f, 2.5f)]
    public float scoreMultiplier = 1f;
    
    [Range(0f, 1f)]
    public float perfectZoneMod;
    
    [Header("Effet spécial")]
    public BallSpecialEffect specialEffect;
    public float specialEffectValue;
    public float specialEffectInterval;  // Pour les effets périodiques
    
    [Header("Visuel")]
    public TrailRenderer trailPrefab;
    public ParticleSystem hitEffectPrefab;
    public Color glowColor;
}

public enum BallSpecialEffect
{
    None,
    AutoClutchRebound,    // Rebond automatique si clutch
    AccelerateOverTime,   // Gravité augmente avec le temps
    RandomFreeze,         // Freeze aléatoire d'une barre
    ConsecutivePerfectCombo,  // Parfaits consécutifs = combo
    BonusPiedPoints,      // Points bonus sur PIED
    ChangeProperties,     // Change de propriétés périodiquement
    AllBonusUp            // Tous les bonus +X%
}
```

---

## 6. ENVIRONNEMENTS ET EFFETS

### 6.1 Les 6 environnements

| Monde | Lieu | Effet principal | Effet secondaire | Difficulté mod |
|-------|------|-----------------|------------------|----------------|
| 1 | Abidjan | ☀️ Soleil | 🚗 Bruit trafic | 1.0x |
| 2 | Yamoussoukro | 🌬️ Vent léger | 🕊️ Oiseaux | 1.1x |
| 3 | Bouaké | 💨 Harmattan | 🏜️ Poussière | 1.15x |
| 4 | Korhogo | 🌙 Nuit | 🔥 Feu de camp | 1.2x |
| 5 | Man | 🌧️ Pluie | ⛰️ Brouillard | 1.25x |
| 6 | San Pedro | 🌊 Marée | 🏖️ Plage | 1.3x |

### 6.2 Système de vent

```csharp
public class WindSystem : MonoBehaviour
{
    [Header("Configuration")]
    public bool isActive = false;
    public float minStrength = -0.3f;
    public float maxStrength = 0.3f;
    public float changeInterval = 5f;
    
    [Header("Runtime")]
    private float currentStrength;
    private float targetStrength;
    private float changeTimer;
    
    // Le vent affecte la trajectoire de la balle
    public Vector3 GetWindForce()
    {
        return new Vector3(currentStrength, 0, 0);
    }
    
    // Appelé par BallController après chaque rebond
    public void ApplyWindToBall(Rigidbody ballRb)
    {
        if (!isActive) return;
        
        Vector3 windForce = GetWindForce();
        ballRb.AddForce(windForce, ForceMode.Impulse);
    }
}
```

### 6.3 Système de pluie

```csharp
public class RainSystem : MonoBehaviour
{
    [Header("Configuration")]
    public bool isActive = false;
    public float barsSpeedBonus = 0.15f;  // +15% vitesse
    public ParticleSystem rainParticles;
    public AudioSource rainAudio;
    
    [Header("Visuel")]
    public float screenBlurAmount = 0.1f;
    
    public float GetBarsSpeedModifier()
    {
        return isActive ? (1f + barsSpeedBonus) : 1f;
    }
}
```

### 6.4 Système de marée

```csharp
public class TideSystem : MonoBehaviour
{
    [Header("Configuration")]
    public bool isActive = false;
    public float cycleTime = 8f;        // Secondes pour un cycle complet
    public float amplitude = 0.2f;      // ±20% de variation
    
    [Header("Runtime")]
    private float cycleProgress;
    
    void Update()
    {
        if (!isActive) return;
        
        cycleProgress += Time.deltaTime / cycleTime;
        if (cycleProgress >= 1f) cycleProgress -= 1f;
    }
    
    // Retourne un modificateur qui oscille entre (1-amplitude) et (1+amplitude)
    public float GetTideModifier()
    {
        if (!isActive) return 1f;
        
        // Utilise une courbe sinusoïdale
        float wave = Mathf.Sin(cycleProgress * Mathf.PI * 2f);
        return 1f + (wave * amplitude);
    }
}
```

### 6.5 Structure de données d'environnement

```csharp
[CreateAssetMenu(fileName = "Environment", menuName = "MariamJongle/Environment")]
public class EnvironmentData : ScriptableObject
{
    [Header("Identification")]
    public string id;
    public string displayName;
    public string cityName;
    public int worldIndex;
    
    [Header("Visuel")]
    public GameObject stagePrefab;
    public Material skyboxMaterial;
    public Color ambientColor;
    public Color fogColor;
    [Range(0f, 0.1f)]
    public float fogDensity;
    public Sprite backgroundSprite;
    
    [Header("Éclairage")]
    public float lightIntensity = 1f;
    public Color lightColor = Color.white;
    public Vector3 lightDirection;
    
    [Header("Effets météo")]
    public WeatherType primaryWeather;
    public WeatherType secondaryWeather;
    
    [Header("Vent")]
    public bool hasWind;
    [Range(-0.5f, 0.5f)]
    public float windStrengthMin;
    [Range(-0.5f, 0.5f)]
    public float windStrengthMax;
    public float windChangeInterval = 5f;
    
    [Header("Pluie")]
    public bool hasRain;
    [Range(0f, 0.3f)]
    public float rainBarsSpeedBonus;
    public ParticleSystem rainParticlesPrefab;
    
    [Header("Marée")]
    public bool hasTide;
    public float tideCycleTime = 8f;
    [Range(0f, 0.3f)]
    public float tideAmplitude;
    
    [Header("Autres effets")]
    public bool hasNightMode;
    public bool hasHarmattan;
    [Range(0f, 1f)]
    public float harmattanVisibilityReduction;
    
    [Header("Difficulté")]
    [Range(0.8f, 1.5f)]
    public float difficultyModifier = 1f;
    
    [Header("Audio")]
    public AudioClip ambientLoop;
    [Range(0f, 1f)]
    public float ambientVolume = 0.3f;
    public AudioClip[] musicTracks;
}

public enum WeatherType
{
    Clear,
    Wind,
    Harmattan,
    Rain,
    Night,
    Tide,
    Fog
}
```

---

## 7. TYPES D'OBJECTIFS

### 7.1 Implémentation des objectifs

```csharp
public abstract class LevelObjective : ScriptableObject
{
    public string objectiveId;
    public string displayName;
    public string description;
    public Sprite icon;
    
    // Seuils pour les étoiles
    public int star1Threshold;
    public int star2Threshold;
    public int star3Threshold;
    
    public abstract bool IsCompleted(GameplayState state);
    public abstract float GetProgress(GameplayState state);
    public abstract string GetProgressText(GameplayState state);
    public abstract int CalculateStars(GameplayState state);
}

// Score Objective
[CreateAssetMenu(fileName = "ScoreObjective", menuName = "MariamJongle/Objectives/Score")]
public class ScoreObjective : LevelObjective
{
    public int targetScore;
    
    public override bool IsCompleted(GameplayState state)
    {
        return state.currentScore >= targetScore;
    }
    
    public override float GetProgress(GameplayState state)
    {
        return (float)state.currentScore / targetScore;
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
}

// Survival Objective
[CreateAssetMenu(fileName = "SurvivalObjective", menuName = "MariamJongle/Objectives/Survival")]
public class SurvivalObjective : LevelObjective
{
    public float targetTime;  // En secondes
    
    public override bool IsCompleted(GameplayState state)
    {
        return state.elapsedTime >= targetTime;
    }
    
    public override float GetProgress(GameplayState state)
    {
        return state.elapsedTime / targetTime;
    }
    
    public override string GetProgressText(GameplayState state)
    {
        return $"{state.elapsedTime:F1}s / {targetTime:F0}s";
    }
    
    public override int CalculateStars(GameplayState state)
    {
        if (state.elapsedTime >= star3Threshold) return 3;
        if (state.elapsedTime >= star2Threshold) return 2;
        if (state.elapsedTime >= star1Threshold) return 1;
        return 0;
    }
}

// Combo/Stars Objective
[CreateAssetMenu(fileName = "ComboObjective", menuName = "MariamJongle/Objectives/Combo")]
public class ComboObjective : LevelObjective
{
    public int targetStars;
    
    public override bool IsCompleted(GameplayState state)
    {
        return state.starsCollected >= targetStars;
    }
    
    public override float GetProgress(GameplayState state)
    {
        return (float)state.starsCollected / targetStars;
    }
    
    public override string GetProgressText(GameplayState state)
    {
        return $"{state.starsCollected} / {targetStars} ⭐";
    }
    
    public override int CalculateStars(GameplayState state)
    {
        if (state.starsCollected >= star3Threshold) return 3;
        if (state.starsCollected >= star2Threshold) return 2;
        if (state.starsCollected >= star1Threshold) return 1;
        return 0;
    }
}

// Member-specific Objective
[CreateAssetMenu(fileName = "MemberObjective", menuName = "MariamJongle/Objectives/Member")]
public class MemberObjective : LevelObjective
{
    public MemberType targetMember;  // Pied, Tete, Epaule
    public int targetTaps;
    
    public override bool IsCompleted(GameplayState state)
    {
        return state.memberTaps[targetMember] >= targetTaps;
    }
    
    public override float GetProgress(GameplayState state)
    {
        return (float)state.memberTaps[targetMember] / targetTaps;
    }
    
    public override string GetProgressText(GameplayState state)
    {
        string memberIcon = targetMember switch
        {
            MemberType.Pied => "🦶",
            MemberType.Tete => "🗣️",
            MemberType.Epaule => "💪",
            _ => ""
        };
        return $"{memberIcon} {state.memberTaps[targetMember]} / {targetTaps}";
    }
    
    public override int CalculateStars(GameplayState state)
    {
        int taps = state.memberTaps[targetMember];
        if (taps >= star3Threshold) return 3;
        if (taps >= star2Threshold) return 2;
        if (taps >= star1Threshold) return 1;
        return 0;
    }
}

// Flawless Objective (no missed stars)
[CreateAssetMenu(fileName = "FlawlessObjective", menuName = "MariamJongle/Objectives/Flawless")]
public class FlawlessObjective : LevelObjective
{
    public int minimumStars;  // Minimum d'étoiles à collecter
    
    public override bool IsCompleted(GameplayState state)
    {
        return state.missedStars == 0 && state.starsCollected >= minimumStars;
    }
    
    public override float GetProgress(GameplayState state)
    {
        if (state.missedStars > 0) return 0f;
        return (float)state.starsCollected / minimumStars;
    }
    
    public override string GetProgressText(GameplayState state)
    {
        if (state.missedStars > 0)
            return $"❌ {state.missedStars} ratée(s)";
        return $"✓ {state.starsCollected} / {minimumStars} ⭐";
    }
    
    public override int CalculateStars(GameplayState state)
    {
        if (state.missedStars > 0) return 0;
        if (state.starsCollected >= star3Threshold) return 3;
        if (state.starsCollected >= star2Threshold) return 2;
        if (state.starsCollected >= star1Threshold) return 1;
        return 0;
    }
}
```

---

## 8. PATTERNS DE RYTHME

### 8.1 Implémentation des patterns

```csharp
[CreateAssetMenu(fileName = "StarPattern", menuName = "MariamJongle/Patterns/StarPattern")]
public class StarPatternData : ScriptableObject
{
    public string patternId;
    public string displayName;
    public PatternType patternType;
    
    [Header("Timing")]
    public float baseInterval = 3f;        // Intervalle de base entre étoiles
    public float intervalVariation = 0.5f; // Variation aléatoire
    
    [Header("Séquence (pour patterns séquentiels)")]
    public MemberType[] sequence;          // Ex: Pied, Tete, Epaule, Bonus
    
    [Header("Multi-étoiles")]
    public int simultaneousStars = 1;      // 1 = normal, 2 = double, 3 = triple
    public float multiStarDelay = 0.1f;    // Délai entre étoiles simultanées
    
    [Header("Pattern spécial")]
    public bool isBurst;                   // Rafale d'étoiles
    public int burstCount = 5;
    public float burstInterval = 0.3f;
    
    public bool hasSilence;                // Période sans étoiles
    public float silenceDuration = 5f;
    public int starsAfterSilence = 4;
}

public enum PatternType
{
    Random,
    Sequence,
    Double,
    Triple,
    Burst,
    Silence,
    PingPong,
    Stairs
}

public class StarPatternController : MonoBehaviour
{
    [SerializeField] private StarPatternData currentPattern;
    
    private int sequenceIndex = 0;
    private float patternTimer = 0f;
    private bool inSilence = false;
    private bool inBurst = false;
    private int burstRemaining = 0;
    
    public StarSpawnData GetNextStar()
    {
        switch (currentPattern.patternType)
        {
            case PatternType.Random:
                return GetRandomStar();
                
            case PatternType.Sequence:
                return GetSequenceStar();
                
            case PatternType.Double:
                return GetDoubleStar();
                
            case PatternType.Triple:
                return GetTripleStar();
                
            case PatternType.Burst:
                return GetBurstStar();
                
            case PatternType.Silence:
                return GetSilenceStar();
                
            case PatternType.PingPong:
                return GetPingPongStar();
                
            case PatternType.Stairs:
                return GetStairsStar();
                
            default:
                return GetRandomStar();
        }
    }
    
    private StarSpawnData GetRandomStar()
    {
        MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule, MemberType.Bonus };
        MemberType selected = members[Random.Range(0, members.Length)];
        
        return new StarSpawnData
        {
            members = new[] { selected },
            delay = currentPattern.baseInterval + Random.Range(-currentPattern.intervalVariation, currentPattern.intervalVariation)
        };
    }
    
    private StarSpawnData GetSequenceStar()
    {
        MemberType member = currentPattern.sequence[sequenceIndex];
        sequenceIndex = (sequenceIndex + 1) % currentPattern.sequence.Length;
        
        return new StarSpawnData
        {
            members = new[] { member },
            delay = currentPattern.baseInterval
        };
    }
    
    private StarSpawnData GetDoubleStar()
    {
        // Choisir 2 membres différents
        List<MemberType> available = new List<MemberType> 
        { 
            MemberType.Pied, MemberType.Tete, MemberType.Epaule, MemberType.Bonus 
        };
        
        MemberType first = available[Random.Range(0, available.Count)];
        available.Remove(first);
        MemberType second = available[Random.Range(0, available.Count)];
        
        return new StarSpawnData
        {
            members = new[] { first, second },
            delay = currentPattern.baseInterval * 1.5f  // Plus de temps pour 2 étoiles
        };
    }
    
    private StarSpawnData GetTripleStar()
    {
        return new StarSpawnData
        {
            members = new[] { MemberType.Pied, MemberType.Tete, MemberType.Epaule },
            delay = currentPattern.baseInterval * 2f
        };
    }
    
    private StarSpawnData GetBurstStar()
    {
        if (!inBurst)
        {
            inBurst = true;
            burstRemaining = currentPattern.burstCount;
        }
        
        MemberType[] members = { MemberType.Pied, MemberType.Tete, MemberType.Epaule, MemberType.Bonus };
        MemberType selected = members[Random.Range(0, members.Length)];
        
        burstRemaining--;
        if (burstRemaining <= 0)
        {
            inBurst = false;
        }
        
        return new StarSpawnData
        {
            members = new[] { selected },
            delay = inBurst ? currentPattern.burstInterval : currentPattern.baseInterval * 2f
        };
    }
    
    private StarSpawnData GetSilenceStar()
    {
        if (!inSilence && Random.value < 0.2f)  // 20% chance de déclencher silence
        {
            inSilence = true;
            return new StarSpawnData
            {
                members = new MemberType[0],  // Pas d'étoile
                delay = currentPattern.silenceDuration
            };
        }
        
        if (inSilence)
        {
            inSilence = false;
            // Explosion d'étoiles après silence
            List<MemberType> members = new List<MemberType>();
            for (int i = 0; i < currentPattern.starsAfterSilence; i++)
            {
                MemberType[] allMembers = { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
                members.Add(allMembers[Random.Range(0, allMembers.Length)]);
            }
            
            return new StarSpawnData
            {
                members = members.ToArray(),
                delay = 0.3f,
                isSequential = true,
                sequenceInterval = 0.4f
            };
        }
        
        return GetRandomStar();
    }
    
    private StarSpawnData GetPingPongStar()
    {
        // Alterne entre 2 membres
        MemberType[] pingPong = { MemberType.Pied, MemberType.Epaule };
        MemberType selected = pingPong[sequenceIndex % 2];
        sequenceIndex++;
        
        return new StarSpawnData
        {
            members = new[] { selected },
            delay = currentPattern.baseInterval * 0.7f
        };
    }
    
    private StarSpawnData GetStairsStar()
    {
        // Monte: Pied -> Tete -> Epaule, puis descend: Epaule -> Tete -> Pied
        MemberType[] stairs = { 
            MemberType.Pied, MemberType.Tete, MemberType.Epaule,
            MemberType.Tete, MemberType.Pied 
        };
        MemberType selected = stairs[sequenceIndex % stairs.Length];
        sequenceIndex++;
        
        return new StarSpawnData
        {
            members = new[] { selected },
            delay = currentPattern.baseInterval * 0.8f
        };
    }
}

public struct StarSpawnData
{
    public MemberType[] members;
    public float delay;
    public bool isSequential;
    public float sequenceInterval;
}
```

---

## 9. ÉLÉMENTS SPÉCIAUX

### 9.1 Implémentation des éléments

```csharp
public abstract class SpecialElement : MonoBehaviour
{
    public string elementId;
    public string displayName;
    public float duration;
    public Sprite icon;
    public AudioClip activationSound;
    public ParticleSystem activationEffect;
    
    public abstract void Activate(GameplayController game);
    public abstract void Deactivate(GameplayController game);
}

// Étoile dorée - +3 combo
public class GoldStarElement : SpecialElement
{
    public int comboBonus = 3;
    
    public override void Activate(GameplayController game)
    {
        game.comboSystem.AddCombo(comboBonus);
        game.audioManager.PlaySFX(activationSound);
        Instantiate(activationEffect, transform.position, Quaternion.identity);
    }
    
    public override void Deactivate(GameplayController game) { }
}

// Étoile filante - passe vite, +5 combo
public class ShootingStarElement : SpecialElement
{
    public int comboBonus = 5;
    public float lifeTime = 1.5f;  // Beaucoup plus court
    
    void Start()
    {
        // Animation de passage rapide
        StartCoroutine(ShootAcross());
    }
    
    private IEnumerator ShootAcross()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position + Vector3.left * 2f;
        Vector3 endPos = transform.position + Vector3.right * 2f;
        
        while (elapsed < lifeTime)
        {
            transform.position = Vector3.Lerp(startPos, endPos, elapsed / lifeTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Ratée si pas collectée
        Destroy(gameObject);
    }
    
    public override void Activate(GameplayController game)
    {
        game.comboSystem.AddCombo(comboBonus);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game) { }
}

// Gel - freeze une barre
public class FreezeElement : SpecialElement
{
    public MemberType targetMember;
    public float freezeDuration = 3f;
    
    public override void Activate(GameplayController game)
    {
        game.barSystem.FreezeBar(targetMember, freezeDuration);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.barSystem.UnfreezeBar(targetMember);
    }
}

// Feu - barre brûle 2x plus vite
public class FireElement : SpecialElement
{
    public MemberType targetMember;
    public float speedMultiplier = 2f;
    public float fireDuration = 4f;
    
    public override void Activate(GameplayController game)
    {
        game.barSystem.ApplySpeedModifier(targetMember, speedMultiplier, fireDuration);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.barSystem.RemoveSpeedModifier(targetMember);
    }
}

// Fantôme - barre invisible
public class GhostElement : SpecialElement
{
    public MemberType targetMember;
    public float invisibleDuration = 2f;
    
    public override void Activate(GameplayController game)
    {
        game.uiManager.HideBar(targetMember, invisibleDuration);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.uiManager.ShowBar(targetMember);
    }
}

// Swap - échange 2 barres
public class SwapElement : SpecialElement
{
    public MemberType member1;
    public MemberType member2;
    
    public override void Activate(GameplayController game)
    {
        game.barSystem.SwapBars(member1, member2);
        game.uiManager.AnimateBarSwap(member1, member2);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game) { }
}

// Éclair - toutes les barres accélèrent
public class LightningElement : SpecialElement
{
    public float speedMultiplier = 1.5f;
    public float lightningDuration = 3f;
    
    public override void Activate(GameplayController game)
    {
        game.barSystem.ApplyGlobalSpeedModifier(speedMultiplier, lightningDuration);
        game.uiManager.FlashScreen(Color.yellow);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.barSystem.RemoveGlobalSpeedModifier();
    }
}

// Diamant - remplit toutes les barres
public class DiamondElement : SpecialElement
{
    public override void Activate(GameplayController game)
    {
        game.barSystem.RefillAllBars();
        game.uiManager.PlayDiamondEffect();
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game) { }
}

// Vortex - étoiles tournent entre boutons
public class VortexElement : SpecialElement
{
    public float rotationSpeed = 2f;
    public float vortexDuration = 5f;
    
    public override void Activate(GameplayController game)
    {
        game.starSystem.StartVortexMode(rotationSpeed, vortexDuration);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.starSystem.StopVortexMode();
    }
}

// Masque - cache quel membre a l'étoile
public class MaskElement : SpecialElement
{
    public float maskDuration = 4f;
    
    public override void Activate(GameplayController game)
    {
        game.starSystem.EnableMaskMode(maskDuration);
        game.audioManager.PlaySFX(activationSound);
    }
    
    public override void Deactivate(GameplayController game)
    {
        game.starSystem.DisableMaskMode();
    }
}
```

---

## 10. MODIFICATEURS DE NIVEAU

### 10.1 Implémentation des modificateurs

```csharp
[CreateAssetMenu(fileName = "LevelModifier", menuName = "MariamJongle/Levels/Modifier")]
public class LevelModifierData : ScriptableObject
{
    public string modifierId;
    public string displayName;
    public string description;
    public Sprite icon;
    public ModifierType modifierType;
    
    [Range(0.5f, 3f)]
    public float difficultyMultiplier = 1f;
    
    [Header("Paramètres spécifiques")]
    public float parameterValue;
    public float parameterDuration;
    public float parameterInterval;
}

public enum ModifierType
{
    Mirror,      // Boutons inversés
    Night,       // Écran sombre
    Shake,       // Écran tremble
    Silence,     // Pas de musique
    Blind,       // Barres cachées
    Mono,        // Un bouton à la fois
    Rush,        // Étoiles non-stop
    Zen,         // Pas de game over
    Hardcore,    // 1 erreur = game over
    Random       // Effets aléatoires
}

public class LevelModifierController : MonoBehaviour
{
    private List<LevelModifierData> activeModifiers = new List<LevelModifierData>();
    private GameplayController game;
    
    public void ApplyModifiers(List<LevelModifierData> modifiers)
    {
        activeModifiers = modifiers;
        
        foreach (var mod in modifiers)
        {
            ApplyModifier(mod);
        }
    }
    
    private void ApplyModifier(LevelModifierData mod)
    {
        switch (mod.modifierType)
        {
            case ModifierType.Mirror:
                ApplyMirror();
                break;
                
            case ModifierType.Night:
                ApplyNight(mod.parameterValue);
                break;
                
            case ModifierType.Shake:
                ApplyShake(mod.parameterValue);
                break;
                
            case ModifierType.Silence:
                ApplySilence();
                break;
                
            case ModifierType.Blind:
                ApplyBlind(mod.parameterValue, mod.parameterInterval);
                break;
                
            case ModifierType.Mono:
                ApplyMono();
                break;
                
            case ModifierType.Rush:
                ApplyRush();
                break;
                
            case ModifierType.Zen:
                ApplyZen();
                break;
                
            case ModifierType.Hardcore:
                ApplyHardcore();
                break;
                
            case ModifierType.Random:
                StartCoroutine(ApplyRandom(mod.parameterInterval));
                break;
        }
    }
    
    private void ApplyMirror()
    {
        // Inverse les contrôles Pied <-> Épaule
        game.inputManager.SwapControls(MemberType.Pied, MemberType.Epaule);
        game.uiManager.SwapButtonPositions(MemberType.Pied, MemberType.Epaule);
    }
    
    private void ApplyNight(float darkness)
    {
        game.uiManager.SetScreenDarkness(darkness);
    }
    
    private void ApplyShake(float intensity)
    {
        game.cameraController.EnableShake(intensity);
    }
    
    private void ApplySilence()
    {
        game.audioManager.MuteMusic();
    }
    
    private void ApplyBlind(float hideDuration, float interval)
    {
        StartCoroutine(BlindCycle(hideDuration, interval));
    }
    
    private IEnumerator BlindCycle(float hideDuration, float interval)
    {
        while (game.isPlaying)
        {
            yield return new WaitForSeconds(interval);
            game.uiManager.HideAllBars();
            yield return new WaitForSeconds(hideDuration);
            game.uiManager.ShowAllBars();
        }
    }
    
    private void ApplyMono()
    {
        game.barSystem.EnableMonoMode();
    }
    
    private void ApplyRush()
    {
        game.starSystem.SetRushMode(true);
    }
    
    private void ApplyZen()
    {
        game.SetZenMode(true);  // Pas de game over
    }
    
    private void ApplyHardcore()
    {
        game.SetHardcoreMode(true);  // 1 erreur = game over
    }
    
    private IEnumerator ApplyRandom(float interval)
    {
        ModifierType[] randomEffects = {
            ModifierType.Mirror,
            ModifierType.Shake,
            ModifierType.Blind
        };
        
        while (game.isPlaying)
        {
            yield return new WaitForSeconds(interval);
            
            ModifierType effect = randomEffects[Random.Range(0, randomEffects.Length)];
            ApplyTemporaryEffect(effect, 5f);
        }
    }
    
    private void ApplyTemporaryEffect(ModifierType effect, float duration)
    {
        // Appliquer effet temporaire
        StartCoroutine(TemporaryEffectCoroutine(effect, duration));
    }
    
    private IEnumerator TemporaryEffectCoroutine(ModifierType effect, float duration)
    {
        // Appliquer
        switch (effect)
        {
            case ModifierType.Mirror:
                ApplyMirror();
                break;
            case ModifierType.Shake:
                ApplyShake(0.5f);
                break;
            case ModifierType.Blind:
                game.uiManager.HideAllBars();
                break;
        }
        
        yield return new WaitForSeconds(duration);
        
        // Retirer
        switch (effect)
        {
            case ModifierType.Mirror:
                game.inputManager.ResetControls();
                game.uiManager.ResetButtonPositions();
                break;
            case ModifierType.Shake:
                game.cameraController.DisableShake();
                break;
            case ModifierType.Blind:
                game.uiManager.ShowAllBars();
                break;
        }
    }
}
```

---

## 11. SYSTÈME DE BOSS

### 11.1 Les 6 Boss

| Boss | Monde | Lieu | Mécanique unique | Phases |
|------|-------|------|------------------|--------|
| Le Pont HKB | 1 | Abidjan | Vagues de trafic | 3 |
| La Basilique | 2 | Yamoussoukro | Étoiles en formation | 4 |
| Le Grand Marché | 3 | Bouaké | 5ème bouton temporaire | 3 |
| Le Masque Sénoufo | 4 | Korhogo | Transformation + contrôles inversés | 4 |
| Les 18 Montagnes | 5 | Man | Gravité changeante | 5 |
| Le Port | 6 | San Pedro | Vagues (barres ondulent) | 4 |

### 11.2 Structure de données Boss

```csharp
[CreateAssetMenu(fileName = "BossLevel", menuName = "MariamJongle/Levels/Boss")]
public class BossLevelData : ScriptableObject
{
    [Header("Identification")]
    public string bossId;
    public string bossName;
    public string bossTitle;
    public string description;
    public int worldIndex;
    public Sprite bossPortrait;
    
    [Header("Durée totale")]
    public float totalDuration = 120f;  // 2 minutes par défaut
    
    [Header("Phases")]
    public BossPhaseData[] phases;
    
    [Header("Victoire")]
    public int star1Time;   // Temps pour 1 étoile
    public int star2Time;   // Temps pour 2 étoiles
    public int star3Time;   // Temps pour 3 étoiles (= totalDuration)
    
    [Header("Récompenses")]
    public int caurisReward;
    public EquipmentData bonusReward;  // Équipement débloqué
    
    [Header("Visuel")]
    public GameObject bossPrefab;
    public AudioClip bossMusic;
    public AudioClip victoryMusic;
}

[System.Serializable]
public class BossPhaseData
{
    public string phaseName;
    public float startTime;        // Quand cette phase commence
    public float duration;         // Durée de la phase
    
    [Header("Gameplay")]
    public float barsSpeedMultiplier = 1f;
    public StarPatternData starPattern;
    public SpecialElementType[] activeElements;
    public LevelModifierData[] activeModifiers;
    
    [Header("Mécanique spéciale")]
    public BossMechanicType specialMechanic;
    public float mechanicParameter;
    
    [Header("Visuel")]
    public string phaseDialogue;   // Ce que le boss dit
    public Color phaseColor;
    public ParticleSystem phaseEffect;
}

public enum BossMechanicType
{
    None,
    TrafficWaves,      // Boss 1: Vagues de vitesse
    StarFormation,     // Boss 2: Étoiles en formation
    FifthButton,       // Boss 3: Bouton supplémentaire
    ControlSwap,       // Boss 4: Contrôles inversés
    GravityChange,     // Boss 5: Gravité variable
    TideWaves          // Boss 6: Barres ondulent
}
```

### 11.3 Exemple : Boss 1 - Le Pont HKB

```csharp
// Création du Boss 1
BossLevelData boss1 = new BossLevelData
{
    bossId = "BOSS_1_HKB",
    bossName = "Le Pont HKB",
    bossTitle = "Gardien d'Abidjan",
    description = "La circulation est folle ! Les barres accélèrent par vagues.",
    worldIndex = 1,
    totalDuration = 120f,
    
    phases = new BossPhaseData[]
    {
        // Phase 1: L'Éveil (0-40s)
        new BossPhaseData
        {
            phaseName = "L'Éveil",
            startTime = 0f,
            duration = 40f,
            barsSpeedMultiplier = 1.0f,
            specialMechanic = BossMechanicType.None,
            phaseDialogue = "Bienvenue sur le pont... si tu survis !",
            phaseColor = Color.white
        },
        
        // Phase 2: Heure de pointe (40-80s)
        new BossPhaseData
        {
            phaseName = "Heure de Pointe",
            startTime = 40f,
            duration = 40f,
            barsSpeedMultiplier = 1.3f,
            specialMechanic = BossMechanicType.TrafficWaves,
            mechanicParameter = 8f,  // Vague toutes les 8 secondes
            phaseDialogue = "C'est l'heure de pointe !",
            phaseColor = Color.yellow
        },
        
        // Phase 3: Chaos total (80-120s)
        new BossPhaseData
        {
            phaseName = "Chaos Total",
            startTime = 80f,
            duration = 40f,
            barsSpeedMultiplier = 1.6f,
            specialMechanic = BossMechanicType.TrafficWaves,
            mechanicParameter = 4f,  // Vague toutes les 4 secondes
            starPattern = burstPattern,
            phaseDialogue = "GBAKA! WÔRÔ-WÔRÔ! TAXI!",
            phaseColor = Color.red
        }
    },
    
    star1Time = 60,   // Survivre 1 min = 1 étoile
    star2Time = 90,   // Survivre 1:30 = 2 étoiles
    star3Time = 120,  // Survivre 2 min = 3 étoiles
    
    caurisReward = 200
};
```

### 11.4 Contrôleur de Boss

```csharp
public class BossController : MonoBehaviour
{
    [SerializeField] private BossLevelData bossData;
    [SerializeField] private GameplayController game;
    
    private int currentPhaseIndex = 0;
    private float bossTimer = 0f;
    private bool isBossActive = false;
    
    public void StartBoss()
    {
        isBossActive = true;
        bossTimer = 0f;
        currentPhaseIndex = 0;
        
        ApplyPhase(bossData.phases[0]);
        game.audioManager.PlayMusic(bossData.bossMusic);
    }
    
    void Update()
    {
        if (!isBossActive) return;
        
        bossTimer += Time.deltaTime;
        
        // Vérifier changement de phase
        CheckPhaseTransition();
        
        // Vérifier victoire
        if (bossTimer >= bossData.totalDuration)
        {
            BossDefeated();
        }
        
        // Exécuter mécanique spéciale de la phase
        ExecutePhaseMechanic();
    }
    
    private void CheckPhaseTransition()
    {
        if (currentPhaseIndex >= bossData.phases.Length - 1) return;
        
        BossPhaseData nextPhase = bossData.phases[currentPhaseIndex + 1];
        if (bossTimer >= nextPhase.startTime)
        {
            currentPhaseIndex++;
            ApplyPhase(nextPhase);
        }
    }
    
    private void ApplyPhase(BossPhaseData phase)
    {
        // Afficher dialogue
        game.uiManager.ShowBossDialogue(phase.phaseDialogue);
        
        // Changer couleur ambiance
        game.uiManager.SetAmbientColor(phase.phaseColor);
        
        // Appliquer multiplicateur de vitesse
        game.barSystem.SetGlobalSpeedMultiplier(phase.barsSpeedMultiplier);
        
        // Changer pattern d'étoiles
        if (phase.starPattern != null)
        {
            game.starSystem.SetPattern(phase.starPattern);
        }
        
        // Activer éléments spéciaux
        foreach (var element in phase.activeElements)
        {
            game.elementSystem.EnableElement(element);
        }
        
        // Activer modificateurs
        foreach (var modifier in phase.activeModifiers)
        {
            game.modifierController.ApplyModifier(modifier);
        }
        
        // Jouer effet de phase
        if (phase.phaseEffect != null)
        {
            Instantiate(phase.phaseEffect, transform.position, Quaternion.identity);
        }
    }
    
    private void ExecutePhaseMechanic()
    {
        BossPhaseData currentPhase = bossData.phases[currentPhaseIndex];
        
        switch (currentPhase.specialMechanic)
        {
            case BossMechanicType.TrafficWaves:
                ExecuteTrafficWaves(currentPhase.mechanicParameter);
                break;
                
            case BossMechanicType.GravityChange:
                ExecuteGravityChange(currentPhase.mechanicParameter);
                break;
                
            case BossMechanicType.TideWaves:
                ExecuteTideWaves(currentPhase.mechanicParameter);
                break;
                
            // ... autres mécaniques
        }
    }
    
    private float lastWaveTime = 0f;
    private void ExecuteTrafficWaves(float interval)
    {
        if (bossTimer - lastWaveTime >= interval)
        {
            lastWaveTime = bossTimer;
            
            // Créer une vague de vitesse
            StartCoroutine(SpeedWave());
        }
    }
    
    private IEnumerator SpeedWave()
    {
        // Accélérer toutes les barres brièvement
        float originalSpeed = game.barSystem.GetGlobalSpeedMultiplier();
        game.barSystem.SetGlobalSpeedMultiplier(originalSpeed * 2f);
        
        game.uiManager.FlashScreen(Color.yellow);
        game.audioManager.PlaySFX("traffic_wave");
        
        yield return new WaitForSeconds(1.5f);
        
        game.barSystem.SetGlobalSpeedMultiplier(originalSpeed);
    }
    
    private void BossDefeated()
    {
        isBossActive = false;
        
        // Calculer étoiles
        int stars = 3;  // Survécu = 3 étoiles
        
        // Récompenses
        game.currencySystem.AddCauris(bossData.caurisReward);
        
        if (bossData.bonusReward != null)
        {
            game.inventorySystem.UnlockEquipment(bossData.bonusReward);
        }
        
        // Écran de victoire
        game.uiManager.ShowBossVictory(bossData, stars);
        game.audioManager.PlayMusic(bossData.victoryMusic);
    }
}
```

---

## 12. STRUCTURE DES 6 MONDES

### 12.1 Vue d'ensemble

| Monde | Ville | Niveaux | Étoiles max | Étoiles pour débloquer suivant | Nouveaux éléments |
|-------|-------|---------|-------------|--------------------------------|-------------------|
| 1 | Abidjan | 16 | 48 | 20 | ⭐ Bases |
| 2 | Yamoussoukro | 16 | 48 | 50 total | 🌟💫 Étoiles spéciales |
| 3 | Bouaké | 16 | 48 | 90 total | ❄️🔥 Gel/Feu |
| 4 | Korhogo | 16 | 48 | 140 total | 👻🔀 Fantôme/Swap |
| 5 | Man | 16 | 48 | 200 total | ⚡💎 Éclair/Diamant |
| 6 | San Pedro | 16 | 48 | - | 🌀🎭 Vortex/Masque |

### 12.2 Pattern de difficulté par monde

```
Pour chaque monde de 16 niveaux:

Niveau 01:  ██░░░░░░░░  Intro (facile)
Niveau 02:  ███░░░░░░░  Normal
Niveau 03:  ████░░░░░░  Challenge
Niveau 04:  ██░░░░░░░░  REPOS 😌
Niveau 05:  ████░░░░░░  Nouveau concept
Niveau 06:  █████░░░░░  Maîtrise du concept
Niveau 07:  ██████░░░░  Difficile
Niveau 08:  ███░░░░░░░  REPOS 😌
Niveau 09:  █████░░░░░  Combinaison
Niveau 10:  ██████░░░░  Expert
Niveau 11:  ███████░░░  Très difficile
Niveau 12:  ████░░░░░░  REPOS 😌
Niveau 13:  ███████░░░  Préparation boss
Niveau 14:  ████████░░  Intense
Niveau 15:  █████░░░░░  Calme avant tempête
Niveau 16:  ██████████  BOSS 👹
```

---

## 13. DÉTAIL DE TOUS LES NIVEAUX

### 13.1 MONDE 1 : ABIDJAN

```
┌─────────────────────────────────────────────────────────────────┐
│                    MONDE 1 : ABIDJAN                            │
│                 "Le Berceau des Griots"                         │
├─────────────────────────────────────────────────────────────────┤
│ Environnement: Soleil, Trafic urbain                            │
│ Nouvelles mécaniques: Les bases du jeu                          │
│ Multiplicateur difficulté: 1.0x                                 │
└─────────────────────────────────────────────────────────────────┘

NIVEAU 1-1 : PLATEAU (Tutoriel)
├── Objectif: Score 1,000
├── Étoiles: ⭐1,000 ⭐⭐1,500 ⭐⭐⭐2,000
├── Vitesse: SPEED_CONSTANT (0.8x)
├── Pattern: PATTERN_RANDOM
├── Éléments: Aucun (étoiles normales)
├── Modificateurs: Aucun
├── Difficulté: 1/10
└── Description: "Bienvenue à Abidjan ! Apprends les bases."

NIVEAU 1-2 : ADJAMÉ
├── Objectif: Score 1,500
├── Étoiles: ⭐1,500 ⭐⭐2,000 ⭐⭐⭐3,000
├── Vitesse: SPEED_CONSTANT (0.9x)
├── Pattern: PATTERN_RANDOM
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 2/10
└── Description: "Le marché s'anime !"

NIVEAU 1-3 : TREICHVILLE
├── Objectif: Survie 45 secondes
├── Étoiles: ⭐45s ⭐⭐60s ⭐⭐⭐75s
├── Vitesse: SPEED_CONSTANT (1.0x)
├── Pattern: PATTERN_RANDOM
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 3/10
└── Description: "Tiens bon dans le quartier !"

NIVEAU 1-4 : MARCORY (Repos)
├── Objectif: Score 1,200
├── Étoiles: ⭐1,200 ⭐⭐1,800 ⭐⭐⭐2,500
├── Vitesse: SPEED_CONSTANT (0.85x)
├── Pattern: PATTERN_SEQUENCE
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 2/10
└── Description: "Respire un peu..."

NIVEAU 1-5 : COCODY
├── Objectif: Combo - 10 étoiles
├── Étoiles: ⭐10 ⭐⭐15 ⭐⭐⭐20
├── Vitesse: SPEED_CONSTANT (1.0x)
├── Pattern: PATTERN_SEQUENCE
├── Éléments: ⭐ normales, premier tutoriel combo
├── Modificateurs: Aucun
├── Difficulté: 3/10
└── Description: "Attrape les étoiles pour des combos !"

NIVEAU 1-6 : YOPOUGON
├── Objectif: Membre - 30 PIEDS
├── Étoiles: ⭐30 ⭐⭐40 ⭐⭐⭐50
├── Vitesse: SPEED_STAGGERED
├── Pattern: PATTERN_RANDOM
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 4/10
└── Description: "Montre ta technique du pied !"

NIVEAU 1-7 : ABOBO
├── Objectif: Score 2,500
├── Étoiles: ⭐2,500 ⭐⭐3,500 ⭐⭐⭐5,000
├── Vitesse: SPEED_WAVE
├── Pattern: PATTERN_RANDOM
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 5/10
└── Description: "Abobo la joie !"

NIVEAU 1-8 : RIVIERA (Repos)
├── Objectif: Score 2,000
├── Étoiles: ⭐2,000 ⭐⭐2,800 ⭐⭐⭐3,500
├── Vitesse: SPEED_CONSTANT (0.9x)
├── Pattern: PATTERN_SEQUENCE
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 3/10
└── Description: "Pause dans le quartier chic..."

NIVEAU 1-9 : KOUMASSI
├── Objectif: Survie 60 secondes
├── Étoiles: ⭐60s ⭐⭐75s ⭐⭐⭐90s
├── Vitesse: SPEED_PROGRESSIVE
├── Pattern: PATTERN_PINGPONG
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 5/10
└── Description: "Ça accélère !"

NIVEAU 1-10 : PORT-BOUËT
├── Objectif: Score 4,000
├── Étoiles: ⭐4,000 ⭐⭐5,500 ⭐⭐⭐7,000
├── Vitesse: SPEED_BURST
├── Pattern: PATTERN_DOUBLE (intro)
├── Éléments: ⭐ normales, premières doubles
├── Modificateurs: Aucun
├── Difficulté: 6/10
└── Description: "Attention aux vagues du port !"

NIVEAU 1-11 : BINGERVILLE
├── Objectif: Combo - 15 étoiles
├── Étoiles: ⭐15 ⭐⭐20 ⭐⭐⭐25
├── Vitesse: SPEED_WAVE
├── Pattern: PATTERN_BURST
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 6/10
└── Description: "Rafale d'étoiles !"

NIVEAU 1-12 : GRAND-BASSAM (Repos)
├── Objectif: Score 3,000
├── Étoiles: ⭐3,000 ⭐⭐4,000 ⭐⭐⭐5,000
├── Vitesse: SPEED_CONSTANT (0.95x)
├── Pattern: PATTERN_SEQUENCE
├── Éléments: ⭐ normales
├── Modificateurs: MOD_ZEN
├── Difficulté: 2/10
└── Description: "Détente à la plage..."

NIVEAU 1-13 : BANCO
├── Objectif: Parfait - 20 taps parfaits
├── Étoiles: ⭐20 ⭐⭐30 ⭐⭐⭐40
├── Vitesse: SPEED_STAGGERED (1.1x)
├── Pattern: PATTERN_STAIRS
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 7/10
└── Description: "Timing parfait exigé !"

NIVEAU 1-14 : ZONE 4
├── Objectif: Score 6,000
├── Étoiles: ⭐6,000 ⭐⭐8,000 ⭐⭐⭐10,000
├── Vitesse: SPEED_PROGRESSIVE (1.2x max)
├── Pattern: PATTERN_DOUBLE
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 8/10
└── Description: "Le niveau monte !"

NIVEAU 1-15 : PLATEAU DOKUI
├── Objectif: Survie 45 secondes
├── Étoiles: ⭐45s ⭐⭐60s ⭐⭐⭐75s
├── Vitesse: SPEED_INVERSE
├── Pattern: PATTERN_SILENCE
├── Éléments: ⭐ normales
├── Modificateurs: Aucun
├── Difficulté: 5/10
└── Description: "Calme avant la tempête..."

NIVEAU 1-16 : BOSS - LE PONT HKB
├── Type: BOSS
├── Durée: 120 secondes
├── Étoiles: ⭐60s ⭐⭐90s ⭐⭐⭐120s
├── Phases: 3 (voir section Boss)
├── Mécanique: Traffic Waves
├── Récompense: 200 cauris + déblocage Hassan
├── Difficulté: 9/10
└── Description: "Traverse le pont légendaire !"
```

### 13.2 MONDES 2-6 (Structure résumée)

```
MONDE 2: YAMOUSSOUKRO
├── Thème: Capitale politique, vent léger
├── Nouveaux éléments: 🌟 Étoile dorée, 💫 Étoile filante
├── Boss: La Basilique (étoiles en formation)
├── Récompense Boss: Déblocage Benjamin

MONDE 3: BOUAKÉ
├── Thème: Centre commercial, harmattan
├── Nouveaux éléments: ❄️ Gel, 🔥 Feu
├── Boss: Le Grand Marché (5ème bouton)
├── Récompense Boss: Chaussure Lèkè Champion

MONDE 4: KORHOGO
├── Thème: Nord, nuit, tradition
├── Nouveaux éléments: 👻 Fantôme, 🔀 Swap
├── Boss: Le Masque Sénoufo (transformation)
├── Récompense Boss: Balle Masque

MONDE 5: MAN
├── Thème: Montagnes, pluie, brouillard
├── Nouveaux éléments: ⚡ Éclair, 💎 Diamant
├── Boss: Les 18 Montagnes (gravité changeante)
├── Récompense Boss: Tennis Drogba

MONDE 6: SAN PEDRO
├── Thème: Port, océan, marée
├── Nouveaux éléments: 🌀 Vortex, 🎭 Masque
├── Boss: Le Port (vagues de barres)
├── Récompense Boss: Balle Diamant
```

---

## 14. COURBE DE DIFFICULTÉ

### 14.1 Formule de difficulté

```csharp
public float CalculateLevelDifficulty(LevelData level)
{
    float difficulty = 0f;
    
    // Base: monde × position dans le monde
    difficulty += level.worldIndex * 0.15f;
    difficulty += (level.levelIndex / 16f) * 0.3f;
    
    // Type de vitesse
    difficulty += GetSpeedTypeDifficulty(level.speedType);
    
    // Objectif
    difficulty += GetObjectiveDifficulty(level.objective);
    
    // Éléments spéciaux
    foreach (var element in level.specialElements)
    {
        difficulty += GetElementDifficulty(element);
    }
    
    // Modificateurs
    foreach (var mod in level.modifiers)
    {
        difficulty *= mod.difficultyMultiplier;
    }
    
    return Mathf.Clamp(difficulty, 0.1f, 1f);
}
```

### 14.2 Distribution globale

```
Difficulté par niveau (tous mondes confondus):

Niveau 1-4:   ██░░░░░░░░░░░░░░░░░░ (10-20%)
Niveau 5-8:   ████░░░░░░░░░░░░░░░░ (20-30%)
Niveau 9-12:  ██████░░░░░░░░░░░░░░ (30-45%)
Niveau 13-15: ████████░░░░░░░░░░░░ (45-60%)
Niveau 16:    ██████████░░░░░░░░░░ (60-75%) Boss

Monde 1: Base difficulty 1.0x
Monde 2: Base difficulty 1.15x
Monde 3: Base difficulty 1.3x
Monde 4: Base difficulty 1.45x
Monde 5: Base difficulty 1.6x
Monde 6: Base difficulty 1.75x
```

---

## 15. SYSTÈME DE SCORING

### 15.1 Points de base

```csharp
public static class ScoringConfig
{
    // Points par tap
    public const int TAP_NORMAL = 10;
    public const int TAP_GOOD = 30;      // Barre < 40%
    public const int TAP_PERFECT = 50;   // Barre < 20%
    public const int TAP_CLUTCH = 100;   // Barre < 10%
    
    // Bonus étoiles
    public const int STAR_BASE = 100;
    public const int GOLD_STAR_BASE = 300;
    public const int SHOOTING_STAR_BASE = 500;
    
    // Multiplicateurs combo
    public static float GetComboMultiplier(int combo)
    {
        return 1f + (combo * 0.1f);  // x1.1, x1.2, x1.3...
    }
}

public class ScoringSystem
{
    public int CalculateScore(TapData tap, int currentCombo, EquipmentBonuses bonuses)
    {
        int basePoints = GetBasePoints(tap.timing);
        
        // Multiplicateur combo
        float comboMult = ScoringConfig.GetComboMultiplier(currentCombo);
        
        // Bonus équipement
        float equipMult = 1f + bonuses.scoreBonus;
        
        // Bonus personnage
        float charMult = 1f + bonuses.characterScoreBonus;
        
        // Bonus membre (ex: Hassan +5 sur PIED)
        int memberBonus = GetMemberBonus(tap.member, bonuses);
        
        int finalScore = Mathf.RoundToInt(basePoints * comboMult * equipMult * charMult) + memberBonus;
        
        return finalScore;
    }
    
    private int GetBasePoints(TapTiming timing)
    {
        return timing switch
        {
            TapTiming.Normal => ScoringConfig.TAP_NORMAL,
            TapTiming.Good => ScoringConfig.TAP_GOOD,
            TapTiming.Perfect => ScoringConfig.TAP_PERFECT,
            TapTiming.Clutch => ScoringConfig.TAP_CLUTCH,
            _ => 0
        };
    }
}
```

---

## 16. ÉCONOMIE ET DÉBLOCAGE

### 16.1 Gains par action

| Action | Cauris |
|--------|--------|
| Compléter niveau 1 étoile | 20 |
| Compléter niveau 2 étoiles | 35 |
| Compléter niveau 3 étoiles | 50 |
| Compléter Boss | 200 |
| Combo x10 | 20 |
| Combo x20 | 50 |
| Combo x30 | 100 |
| Défi quotidien | 30-100 |
| Connexion quotidienne | 20-100 |
| Regarder pub | 50 |

### 16.2 Déblocage des mondes

```csharp
public static class WorldUnlockRequirements
{
    public static Dictionary<int, int> StarsRequired = new Dictionary<int, int>
    {
        { 1, 0 },     // Monde 1: Gratuit
        { 2, 20 },    // Monde 2: 20 étoiles
        { 3, 50 },    // Monde 3: 50 étoiles totales
        { 4, 90 },    // Monde 4: 90 étoiles totales
        { 5, 140 },   // Monde 5: 140 étoiles totales
        { 6, 200 }    // Monde 6: 200 étoiles totales
    };
}
```

---

## 17. SCRIPTABLEOBJECTS C#

### 17.1 LevelData complet

```csharp
[CreateAssetMenu(fileName = "Level", menuName = "MariamJongle/Levels/Level")]
public class LevelData : ScriptableObject
{
    [Header("Identification")]
    public string levelId;           // "1-3"
    public string levelName;         // "Treichville"
    public string description;
    public int worldIndex;           // 1
    public int levelIndex;           // 3
    public Sprite thumbnail;
    
    [Header("Objectif")]
    public LevelObjective objective;
    
    [Header("Difficulté")]
    [Range(0.5f, 2f)]
    public float baseSpeedMultiplier = 1f;
    public SpeedType speedType;
    public StarPatternData starPattern;
    
    [Header("Éléments spéciaux")]
    public SpecialElementType[] availableElements;
    public float elementSpawnChance = 0.1f;
    
    [Header("Modificateurs")]
    public LevelModifierData[] modifiers;
    
    [Header("Contraintes")]
    public bool piedEnabled = true;
    public bool teteEnabled = true;
    public bool epauleEnabled = true;
    
    [Header("Environnement")]
    public EnvironmentData environment;
    public AudioClip musicOverride;
    
    [Header("Récompenses")]
    public int caurisReward;
    public EquipmentData bonusReward;
    
    [Header("Étoiles")]
    public int star1Threshold;
    public int star2Threshold;
    public int star3Threshold;
}
```

---

## 18. SCRIPTS D'IMPLÉMENTATION

### 18.1 LevelManager

```csharp
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    
    [Header("Données")]
    [SerializeField] private LevelData[] allLevels;
    [SerializeField] private CharacterData[] characters;
    [SerializeField] private ShoeData[] shoes;
    [SerializeField] private BallData[] balls;
    [SerializeField] private EnvironmentData[] environments;
    
    [Header("État courant")]
    private LevelData currentLevel;
    private CharacterData currentCharacter;
    private ShoeData currentShoes;
    private BallData currentBall;
    
    public void LoadLevel(string levelId)
    {
        currentLevel = GetLevelById(levelId);
        if (currentLevel == null)
        {
            Debug.LogError($"Level not found: {levelId}");
            return;
        }
        
        // Charger l'environnement
        EnvironmentManager.Instance.LoadEnvironment(currentLevel.environment);
        
        // Appliquer les paramètres
        ApplyLevelSettings();
        
        // Démarrer le gameplay
        GameplayController.Instance.StartLevel(currentLevel);
    }
    
    private void ApplyLevelSettings()
    {
        // Vitesse des barres
        float speedMod = CalculateSpeedModifier();
        BarSystem.Instance.SetBaseSpeedMultiplier(speedMod);
        
        // Pattern d'étoiles
        StarSystem.Instance.SetPattern(currentLevel.starPattern);
        
        // Éléments spéciaux
        ElementSystem.Instance.SetAvailableElements(currentLevel.availableElements);
        
        // Modificateurs
        ModifierController.Instance.ApplyModifiers(currentLevel.modifiers);
        
        // Contraintes de membres
        InputManager.Instance.SetMemberEnabled(MemberType.Pied, currentLevel.piedEnabled);
        InputManager.Instance.SetMemberEnabled(MemberType.Tete, currentLevel.teteEnabled);
        InputManager.Instance.SetMemberEnabled(MemberType.Epaule, currentLevel.epauleEnabled);
    }
    
    private float CalculateSpeedModifier()
    {
        float speed = currentLevel.baseSpeedMultiplier;
        
        // Modificateurs du personnage
        speed *= currentCharacter.GetAverageSpeedMod();
        
        // Modificateurs des chaussures
        speed *= (1f + currentShoes.allBarsSpeedMod);
        
        // Modificateurs de la balle
        speed *= (1f + currentBall.barsSpeedMod);
        
        // Modificateurs d'environnement
        speed *= currentLevel.environment.difficultyModifier;
        
        return speed;
    }
    
    public LevelData GetLevelById(string id)
    {
        return allLevels.FirstOrDefault(l => l.levelId == id);
    }
    
    public LevelData[] GetLevelsForWorld(int worldIndex)
    {
        return allLevels.Where(l => l.worldIndex == worldIndex).OrderBy(l => l.levelIndex).ToArray();
    }
    
    public bool IsLevelUnlocked(string levelId)
    {
        LevelData level = GetLevelById(levelId);
        if (level == null) return false;
        
        // Premier niveau toujours débloqué
        if (level.levelIndex == 1)
        {
            return IsWorldUnlocked(level.worldIndex);
        }
        
        // Niveau précédent doit être complété
        string previousId = $"{level.worldIndex}-{level.levelIndex - 1}";
        return PlayerProgress.Instance.IsLevelCompleted(previousId);
    }
    
    public bool IsWorldUnlocked(int worldIndex)
    {
        int requiredStars = WorldUnlockRequirements.StarsRequired[worldIndex];
        return PlayerProgress.Instance.TotalStars >= requiredStars;
    }
}
```

### 18.2 GameplayState

```csharp
public class GameplayState
{
    // Score
    public int currentScore;
    public int highScore;
    
    // Temps
    public float elapsedTime;
    public float remainingTime;  // Pour les niveaux avec timer
    
    // Combo
    public int currentCombo;
    public int maxCombo;
    public int starsCollected;
    public int missedStars;
    
    // Membres
    public Dictionary<MemberType, int> memberTaps;
    public Dictionary<MemberType, int> memberPerfects;
    
    // Taps
    public int totalTaps;
    public int perfectTaps;
    public int clutchTaps;
    
    // État
    public bool isPlaying;
    public bool isPaused;
    public bool isGameOver;
    public bool isVictory;
    
    public GameplayState()
    {
        memberTaps = new Dictionary<MemberType, int>
        {
            { MemberType.Pied, 0 },
            { MemberType.Tete, 0 },
            { MemberType.Epaule, 0 },
            { MemberType.Bonus, 0 }
        };
        
        memberPerfects = new Dictionary<MemberType, int>
        {
            { MemberType.Pied, 0 },
            { MemberType.Tete, 0 },
            { MemberType.Epaule, 0 },
            { MemberType.Bonus, 0 }
        };
    }
    
    public void Reset()
    {
        currentScore = 0;
        elapsedTime = 0f;
        currentCombo = 0;
        maxCombo = 0;
        starsCollected = 0;
        missedStars = 0;
        totalTaps = 0;
        perfectTaps = 0;
        clutchTaps = 0;
        
        foreach (var key in memberTaps.Keys.ToList())
        {
            memberTaps[key] = 0;
            memberPerfects[key] = 0;
        }
        
        isPlaying = false;
        isPaused = false;
        isGameOver = false;
        isVictory = false;
    }
}
```

---

## 📋 CHECKLIST D'IMPLÉMENTATION

### Phase 1: Core (Niveaux 1-5)
- [ ] LevelData ScriptableObject
- [ ] LevelManager
- [ ] GameplayState
- [ ] Objectifs: Score, Survie, Combo
- [ ] SpeedType: Constant
- [ ] StarPattern: Random, Sequence
- [ ] 5 premiers niveaux créés

### Phase 2: Expansion (Niveaux 6-16)
- [ ] Objectifs: Member, Perfect, Flawless
- [ ] SpeedType: Wave, Burst, Progressive
- [ ] StarPattern: Double, Burst, PingPong
- [ ] Boss système
- [ ] 11 niveaux restants + Boss

### Phase 3: Équipement
- [ ] CharacterData + 3 personnages
- [ ] ShoeData + 14 chaussures
- [ ] BallData + 12 balles
- [ ] Système de sélection
- [ ] Boutique

### Phase 4: Monde 2-6
- [ ] EnvironmentData + 6 environnements
- [ ] Éléments spéciaux (11 types)
- [ ] Modificateurs (10 types)
- [ ] 80 niveaux supplémentaires
- [ ] 5 Boss supplémentaires

---

**FIN DU DOCUMENT COMPLET**
