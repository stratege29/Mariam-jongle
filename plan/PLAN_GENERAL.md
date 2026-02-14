# PLAN GAMEPLAY 9/10 — "Le Groove du Griot"

> **Objectif** : Transformer Mariam Jongle de "plate-spinner arcade" (5.9/10) en "rhythm-arcade africain" (9/10)
> **Methode** : 6 sprints, code-only, compatibles avec l'architecture existante
> **Changement central** : Ajout du 4eme bouton DJEMBE + systeme de Groove

---

## TABLE DES MATIERES

1. [Diagnostic](#1-diagnostic)
2. [Vision](#2-vision)
3. [Le 4eme Bouton : Djembe](#3-le-4eme-bouton--djembe)
4. [Architecture des Sprints](#4-architecture-des-sprints)
5. [Impact Score Projete](#5-impact-score-projete)
6. [Fichiers Impactes](#6-fichiers-impactes)
7. [Risques et Mitigations](#7-risques-et-mitigations)

---

## 1. DIAGNOSTIC

### Scores actuels vs benchmarks (Beatstar, Cytus II, Piano Tiles 2, Geometry Dash)

| Categorie | Note actuelle | Faiblesse principale |
|-----------|--------------|---------------------|
| Core Loop | 6.0/10 | Action = "remplir des barres", pas "jouer de la musique" |
| Profondeur & Skill | 5.0/10 | Skill plafonne vite, pas de pattern reading |
| Feedback & Juice | 5.5/10 | Bonne fondation (squash/stretch, shake) mais stubs partout |
| Progression | 7.0/10 | Solide F2P, manque battle pass / groove objectives |
| **Rythme** | **3.0/10** | **Decoratif, pas structurel. Le rythme ne change rien au gameplay** |
| Monetisation | 6.5/10 | Standard, manque djembe equipment |
| Identite Culturelle | 9.0/10 | Excellente, zero concurrent |
| Technique | 7.0/10 | Architecture propre, 75% code-only |

**Probleme #1** : Le jeu est vendu comme "rhythm game" mais le rythme est un bonus optionnel (+20pts).
**Probleme #2** : Le skill ceiling plafonne — une fois la rotation maitrisee, plus rien a apprendre.
**Probleme #3** : Le juice est prepare mais vide — les modes Fever/Griot n'ont aucun feedback visuel.

---

## 2. VISION

### De "Plate-Spinner" a "Rhythm-Arcade"

Le gameplay passe de **1 couche** a **3 couches simultanees** :

```
AVANT (1 couche):
  Survie → Garde les barres pleines

APRES (3 couches):
  Couche 1: SURVIE  → Garde les barres pleines (boutons membres)
  Couche 2: COLLECTE → Attrape les etoiles pour le combo (boutons membres + timing)
  Couche 3: RYTHME  → Maintiens le groove au djembe (nouveau bouton)

Les 3 couches interagissent:
  - Haut groove = drain plus lent (survie plus facile)
  - Haut groove = plus d'etoiles (collecte plus riche)
  - Taps membres on-beat = bonus score (rythme recompense partout)
  - Flow State = climax ou tout converge
```

### Le Triangle Magique

```
         RYTHME (Djembe)
          /          \
   buff drain    buff stars
        /              \
   SURVIE ──── stars ──── COLLECTE
  (Barres)               (Combo)
```

Chaque sommet du triangle renforce les deux autres. Le joueur expert gere les 3 simultanement.

---

## 3. LE 4EME BOUTON : DJEMBE

### Placement ecran

```
┌─────────────────────────────────────────┐
│  SCORE: 12,450    COMBO: x8   GROOVE 74%│
│                                         │
│                   Ball                  │
│                  Mariam                 │
│                                         │
│           ╔═══════════════╗             │
│           ║    DJEMBE     ║  ← NOUVEAU
│           ║  ◯━━━●━━━◯   ║  ← Beat indicator
│           ╚═══════════════╝             │
│                                         │
│  ┃████░░┃  ┃██░░░░┃  ┃█░░░░░┃         │
│  ┌──────┐  ┌──────┐  ┌──────┐         │
│  │ PIED │  │ TETE │  │EPAULE│         │
│  └──────┘  └──────┘  └──────┘         │
└─────────────────────────────────────────┘
```

Le djembe est place **au-dessus** des 3 boutons membres, centre horizontalement.
Il est plus large mais moins haut que les boutons membres.
Un anneau de beat indicator pulse autour de lui.

### Mecanique

| Action | Groove | Feedback |
|--------|--------|----------|
| Tap ON-BEAT (±100ms) | +8% | "PERFECT BEAT!" + particules vertes + son aigu |
| Tap NEAR-BEAT (±200ms) | +3% | "GOOD" + son moyen |
| Tap OFF-BEAT | -5% | Son mat + flash rouge leger |
| Pas de tap (par beat) | -2% decay | Anneau ternit progressivement |
| Tap pendant member overheat | +4% + recovery -0.5s | Double reward strategique |

### Paliers de Groove

| Seuil | Nom | Drain mult | Score mult | Effets speciaux |
|-------|-----|-----------|-----------|----------------|
| 0-24% | Silence | x1.0 | x1.0 | Aucun |
| 25-49% | **Cadence** | x0.85 (-15%) | x1.1 (+10%) | Bords ecran pulsent, djembe s'illumine |
| 50-74% | **Rythme** | x0.75 (-25%) | x1.25 (+25%) | Particules dorees, barres pulsent au beat, stars +30% |
| 75-99% | **Transe** | x0.65 (-35%) | x1.5 (+50%) | Aura Mariam, fond vibre, regen +1%/s |
| 100% | **FLOW STATE** | x0.5 (-50%) | x2.0 (x2) | Flash dore, Mariam danse, stars auto-collectees 5s, voix |

### Interactions inter-systemes

| Systeme existant | Modification |
|-----------------|-------------|
| BarController | drain *= GrooveSystem.GetDrainMultiplier() |
| ScoreSystem | score *= GrooveSystem.GetScoreMultiplier() |
| StarController | spawnInterval /= (1 + grooveTier * 0.1f) |
| ComboSystem | timeout *= (grooveTier >= 3 ? 2f : 1f) |
| FatigueSystem | djembe tap pendant overheat accelere recovery |
| BallController | bounce variance reduite a haute groove |
| MariamController | idle anim adapte au groove tier |
| DifficultyManager | drain rate integre groove modifier |

---

## 4. ARCHITECTURE DES SPRINTS

```
Sprint 1 ─→ Sprint 2 ─→ Sprint 3 ─→ Sprint 4 ─→ Sprint 5 ─→ Sprint 6
 (Coeur)    (Bouton)    (Integr.)    (Juice)     (Depth)     (Progr.)
```

| Sprint | Nom | Objectif | Fichiers | Detail |
|--------|-----|----------|----------|--------|
| **1** | Beat & Groove Core | BeatTracker + GrooveSystem + Events | 2 new, 2 mod | [SPRINT_1.md](SPRINT_1.md) |
| **2** | Djembe Input & UI | 4eme bouton + GrooveUI + InputManager | 2 new, 2 mod | [SPRINT_2.md](SPRINT_2.md) |
| **3** | Gameplay Integration | Drain pulse, beat scoring, star quantize | 0 new, 5 mod | [SPRINT_3.md](SPRINT_3.md) |
| **4** | Juice & Feedback | Screen pulse, camera beat, audio, Mariam beat | 2 new, 3 mod | [SPRINT_4.md](SPRINT_4.md) |
| **5** | Depth & Skill Ceiling | Rhythm patterns, Clutch Groove, Chain Combo | 2 new, 3 mod | [SPRINT_5.md](SPRINT_5.md) |
| **6** | Progression & Data | Groove objectives, djembe equipment, level updates | 3 new, 2 mod | [SPRINT_6.md](SPRINT_6.md) |

### Dependances

```
Sprint 1 (BeatTracker, GrooveSystem)
    ↓
Sprint 2 (DjembeButtonUI, InputManager) ← depend de Sprint 1 (events)
    ↓
Sprint 3 (BarController, ScoreSystem, StarController) ← depend de Sprint 1 (GrooveSystem API)
    ↓
Sprint 4 (ScreenPulse, CameraBeat, Audio) ← depend de Sprint 1 (OnBeat event)
    ↓
Sprint 5 (RhythmPatterns, ChainCombo) ← depend de Sprint 1+3 (BeatTracker + scoring)
    ↓
Sprint 6 (GrooveObjective, Equipment) ← depend de Sprint 1+5 (GrooveSystem + patterns)
```

Sprint 3 et Sprint 4 sont **independants** et peuvent etre faits en parallele.

---

## 5. IMPACT SCORE PROJETE

### Avant vs Apres par categorie

| Categorie | Avant | Apres | Delta | Sprint principal |
|-----------|-------|-------|-------|-----------------|
| Core Loop | 6.0 | **9.0** | +3.0 | Sprint 1-2 (Djembe = nouvelle dimension) |
| Profondeur & Skill | 5.0 | **9.0** | +4.0 | Sprint 5 (patterns, clutch groove, chains) |
| Feedback & Juice | 5.5 | **9.0** | +3.5 | Sprint 4 (screen pulse, beat camera, VFX tiers) |
| Progression | 7.0 | **8.5** | +1.5 | Sprint 6 (groove objectives, djembe equipment) |
| **Rythme** | **3.0** | **9.5** | **+6.5** | Sprint 1+3 (BeatTracker, drain pulse, beat scoring) |
| Monetisation | 6.5 | **7.5** | +1.0 | Sprint 6 (djembe equipment purchasable) |
| Identite Culturelle | 9.0 | **9.5** | +0.5 | Sprint 2+4 (djembe instrument africain, sons) |
| Technique | 7.0 | **8.0** | +1.0 | Sprint 1 (BeatTracker audio-synced precis) |

### Calcul final

| Categorie | Poids | Score | Pondere |
|-----------|-------|-------|---------|
| Core Loop | 20% | 9.0 | 1.80 |
| Profondeur | 15% | 9.0 | 1.35 |
| Feedback | 15% | 9.0 | 1.35 |
| Progression | 10% | 8.5 | 0.85 |
| Rythme | 15% | 9.5 | 1.43 |
| Monetisation | 5% | 7.5 | 0.38 |
| Culture | 10% | 9.5 | 0.95 |
| Technique | 10% | 8.0 | 0.80 |
| **TOTAL** | **100%** | | **8.91 → 9/10** |

---

## 6. FICHIERS IMPACTES

### Nouveaux fichiers (11)

| Fichier | Sprint | Namespace | Role |
|---------|--------|-----------|------|
| `Gameplay/BeatTracker.cs` | 1 | .Gameplay | Tracking precis du beat, sync AudioSource |
| `Gameplay/GrooveSystem.cs` | 1 | .Gameplay | Jauge groove, tiers, buffs passifs |
| `UI/DjembeButtonUI.cs` | 2 | .UI | Bouton djembe + beat ring indicator |
| `UI/GrooveUI.cs` | 2 | .UI | Affichage groove meter + tier feedback |
| `UI/ScreenPulseUI.cs` | 4 | .UI | Vignette/glow pulsant au beat |
| `Utils/CameraBeatSync.cs` | 4 | .Utils | Micro-zoom camera au beat |
| `Data/RhythmPatternData.cs` | 5 | .Data | SO pour patterns rythmiques par niveau |
| `Gameplay/ChainComboTracker.cs` | 5 | .Gameplay | Detection pied→tete→epaule on-beat |
| `Data/GrooveObjective.cs` | 6 | .Data | Objectif "maintiens X% groove" |
| `Data/DjembeData.cs` | 6 | .Data | SO pour equipment djembe |
| `Tests/GrooveSystemTests.cs` | 6 | .Tests | Tests EditMode GrooveSystem |

### Fichiers modifies (12)

| Fichier | Sprint(s) | Nature des changements |
|---------|-----------|----------------------|
| `Core/GameEvents.cs` | 1 | +8 events groove/beat |
| `Gameplay/RhythmSystem.cs` | 1 | Refactor → delegation a BeatTracker |
| `Input/InputManager.cs` | 2 | +djembe key binding, +OnDjembePressed |
| `Core/GameManager.cs` | 2 | +GrooveSystem ref, +BeatTracker ref, StartGame reset |
| `Gameplay/BarController.cs` | 3 | Drain pulse au beat, groove drain multiplier |
| `Gameplay/ScoreSystem.cs` | 3 | Beat accuracy bonus, groove score multiplier |
| `Gameplay/StarController.cs` | 3 | Beat-quantized spawn/despawn |
| `Gameplay/ComboSystem.cs` | 3 | Groove-extended timeout |
| `Gameplay/BallController.cs` | 4 | Bounce variance reduite a haute groove |
| `Gameplay/MariamController.cs` | 4 | Beat-synced idle, dance at high groove |
| `Utils/CameraShake.cs` | 4 | Beat-synced camera micro-zoom |
| `Data/LevelData.cs` | 6 | +RhythmPatternData ref, +groove objective |

---

## 7. RISQUES ET MITIGATIONS

| Risque | Impact | Probabilite | Mitigation |
|--------|--------|-------------|-----------|
| Beat tracking imprecis (desync audio) | Haut | Moyen | BeatTracker sync sur AudioSource.time, pas Time.time |
| Groove trop facile a maintenir | Moyen | Moyen | Playtest: ajuster decay rate et off-beat penalty |
| Groove trop dur (frustrant) | Haut | Moyen | Tiers progressifs, tier 0 = aucune penalite, tutoriel |
| 4 boutons trop pour mobile portrait | Haut | Faible | Djembe place en zone separee (pas en ligne avec membres) |
| Performance VFX a haute groove | Moyen | Faible | Object pooling existant, LOD sur particules |
| Complexite ajoutee rebute les casuals | Moyen | Moyen | Djembe optionnel en World 1 (groove decay desactive niveaux 1-1 a 1-5) |

### Strategie de fallback

Si le djembe s'avere trop complexe en playtest :
- **Option A** : Djembe devient auto-tap a basse difficulte (le jeu joue le beat pour toi)
- **Option B** : Groove passif (se remplit quand tu tapes les membres on-beat, sans bouton dedie)
- **Option C** : Djembe uniquement dans les boss levels et un "Groove Mode" optionnel

---

## PROCHAINE ETAPE

Commencer par **[Sprint 1 : Beat & Groove Core](SPRINT_1.md)** — c'est la fondation de tout le reste.
