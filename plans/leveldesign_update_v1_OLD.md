# MARIAM JONGLE - LEVEL DESIGN UPGRADE PLAN
**Version:** 1.0
**Date:** 2026-02-11
**Status:** DRAFT - Ready for Implementation

---

## 📋 EXECUTIVE SUMMARY

**Current State:** 11 levels (1-6 to 1-16) with weak differentiation, missing tutorial (1-1 to 1-5), monotonous progression.

**Goal:** Transform World 1 into a memorable, pedagogical, and addictive 16-level journey through Abidjan that teaches mechanics progressively while maintaining engagement.

**Key Changes:**
- ✅ Add 5 tutorial levels (1-1 to 1-5) with single-member focus
- ✅ Implement member unlock progression (Foot → Head → Shoulder)
- ✅ Rebalance objectives for variety (reduce Score dominance)
- ✅ Add **"signature moments"** per level (unique challenges)
- ✅ Introduce **difficulty modifiers** (visual weather/environmental effects)
- ✅ Widen star thresholds for late-game mastery rewards

---

## 🎮 DESIGN PHILOSOPHY

### Core Pillars (Inspired by Geometry Dash, Beat Saber, Fruit Ninja)

1. **"Show, Don't Tell"** - Mechanics are learned by playing, not reading tutorials
2. **"One New Thing Per Level"** - Each level introduces or emphasizes ONE new concept
3. **"Moment Design"** - Every level has a memorable peak (climax at 60-75% into the level)
4. **"Fail Fast, Retry Faster"** - Levels are 60-120s max, restarting is instant
5. **"Reward Mastery, Not Grind"** - 3-star runs require skill, not luck

### Player Journey Arc (World 1: "Découverte d'Abidjan")

```
Tutorial Zone (1-1 to 1-5): "Les Premiers Pas"
├─ Learn foot control
├─ Introduce head juggling
└─ Master shoulder bounce

Expansion Zone (1-6 to 1-10): "Le Rythme de la Ville"
├─ Combine all members
├─ Introduce combo system
└─ Add speed variations

Mastery Zone (1-11 to 1-15): "L'Épreuve du Griot"
├─ Perfect timing challenges
├─ Environmental hazards (rain, wind, tide)
└─ High-speed endurance

Boss Zone (1-16): "Le Pont HKB - Défi Final"
└─ Combines all mechanics in 120s gauntlet
```

---

## 📊 CURRENT STATE ANALYSIS (11 Levels)

| Issue | Impact | Severity |
|-------|--------|----------|
| **Missing 1-1 to 1-5** | No onboarding, players confused | 🔴 Critical |
| **All 3 members active from 1-6** | No progression feeling | 🔴 Critical |
| **5/11 levels = Score objective** | Monotonous, no variety | 🟡 High |
| **Speed range 0.9-1.3x** | Imperceptible differences | 🟡 High |
| **Level 1-15 undefined pattern** | Potential crash | 🔴 Critical |
| **No environmental modifiers** | Visual sameness | 🟢 Medium |
| **Tight star thresholds** | 3-star feels punishing | 🟢 Medium |

---

## 🎯 PROPOSED LEVEL STRUCTURE (World 1: 16 Levels)

### **ZONE 1: TUTORIAL (1-1 to 1-5) - "Les Premiers Pas"**

#### **1-1: PLATEAU** (Score: 500)
- **Location:** Quartier Plateau
- **Unlock:** Start
- **Members:** **Foot Only** ⚽
- **Objective:** Score 500 points (Star thresholds: 500 / 700 / 1000)
- **Speed:** 0.8x CONSTANT (very slow, forgiving)
- **Pattern:** Sequence (predictable: L-R-L-R)
- **Duration:** 45s
- **Teaching:** Basic foot juggling, tap timing
- **Signature Moment:** Ball glows green on perfect hits (positive reinforcement)
- **Cauris:** 20 base, +5 per star

#### **1-2: ADJAMÉ** (Survival: 30s)
- **Location:** Marché d'Adjamé
- **Unlock:** Complete 1-1
- **Members:** **Foot Only** ⚽
- **Objective:** Survive 30 seconds (Stars: 30s / 40s / 50s)
- **Speed:** 0.9x CONSTANT
- **Pattern:** Random (introduces unpredictability)
- **Duration:** 50s max
- **Teaching:** Sustained focus, timing consistency
- **Signature Moment:** Market crowd cheers at 20s mark (audio cue)
- **Cauris:** 25 base, +6 per star

#### **1-3: TREICHVILLE** (Member: 20 Foot Hits)
- **Location:** Quartier Treichville
- **Unlock:** Complete 1-2
- **Members:** **Foot Only** ⚽
- **Objective:** 20 consecutive foot hits (Stars: 20 / 30 / 40)
- **Speed:** 1.0x CONSTANT
- **Pattern:** PingPong (back-and-forth, teaches positioning)
- **Duration:** 60s
- **Teaching:** Member-specific targeting, precision
- **Signature Moment:** Screen shakes slightly on 10th hit (haptic feedback)
- **Cauris:** 30 base, +7 per star

#### **1-4: COCODY** (Combo: 5)
- **Location:** Quartier Cocody
- **Unlock:** Complete 1-3
- **Members:** **Foot + Head** ⚽👤 (HEAD UNLOCKS HERE)
- **Objective:** Reach 5 combo (Stars: 5 / 8 / 10)
- **Speed:** 0.9x PROGRESSIVE (gradual acceleration)
- **Pattern:** Double (two targets, encourages head use)
- **Duration:** 60s
- **Teaching:** Head juggling, combo building
- **Signature Moment:** Combo counter grows dramatically at x5 (visual payoff)
- **Unlock Message:** "Nouveau membre débloqué : Tête ! 👤"
- **Cauris:** 35 base, +8 per star

#### **1-5: MARCORY** (Score: 1200)
- **Location:** Quartier Marcory
- **Unlock:** Complete 1-4
- **Members:** **Foot + Head** ⚽👤
- **Objective:** Score 1200 (Stars: 1200 / 1600 / 2000)
- **Speed:** 1.0x PROGRESSIVE
- **Pattern:** Burst (rapid multi-hits, tests head mastery)
- **Duration:** 60s
- **Teaching:** Using 2 members fluidly
- **Signature Moment:** "Perfect x3" chain triggers slow-motion effect (0.5s)
- **Cauris:** 40 base, +10 per star

---

### **ZONE 2: EXPANSION (1-6 to 1-10) - "Le Rythme de la Ville"**

#### **1-6: YOPOUGON** (Member: 30 Foot Hits)
- **Location:** Quartier Yopougon
- **Unlock:** Complete 1-5 + **Shoulder Unlocks** 💪
- **Members:** **All Three** ⚽👤💪
- **Objective:** 30 foot hits (Stars: 30 / 40 / 50)
- **Speed:** 1.0x CONSTANT
- **Pattern:** Random
- **Duration:** 60s
- **Teaching:** Shoulder control (high bounces)
- **Signature Moment:** First shoulder hit plays unique "Bam!" sound
- **Unlock Message:** "Nouveau membre débloqué : Épaule ! 💪"
- **Weather:** None (clear day)
- **Cauris:** 45 base, +12 per star

#### **1-7: ABOBO** (Score: 2500)
- **Location:** Quartier Abobo
- **Unlock:** Complete 1-6
- **Members:** All Three ⚽👤💪
- **Objective:** Score 2500 (Stars: 2500 / 3500 / 5000)
- **Speed:** 1.0x PROGRESSIVE (increases every 15s)
- **Pattern:** Sequence
- **Duration:** 75s
- **Teaching:** Adapting to speed changes
- **Signature Moment:** Speed jump at 30s + visual "whoosh" effect
- **Weather:** **Light Wind** 🌬️ (balls drift slightly left/right - cosmetic only)
- **Cauris:** 50 base, +12 per star

#### **1-8: RIVIERA** (Score: 2000)
- **Location:** Quartier Riviera
- **Unlock:** Complete 1-7
- **Members:** All Three ⚽👤💪
- **Objective:** Score 2000 (Stars: 2000 / 3000 / 4000)
- **Speed:** 0.9x CONSTANT (slower, emphasizes accuracy)
- **Pattern:** PingPong
- **Duration:** 75s
- **Teaching:** Precision over speed
- **Signature Moment:** Every 10th perfect hit shows "+50 BONUS" popup
- **Weather:** None (calm evening)
- **Cauris:** 50 base, +13 per star

#### **1-9: KOUMASSI** (Survival: 60s)
- **Location:** Quartier Koumassi
- **Unlock:** Complete 1-8
- **Members:** All Three ⚽👤💪
- **Objective:** Survive 60s (Stars: 60s / 75s / 90s)
- **Speed:** 1.0x FAST_AGGRESSIVE (rapid acceleration after 20s)
- **Pattern:** Random
- **Duration:** 90s max
- **Teaching:** Endurance under pressure
- **Signature Moment:** At 45s, screen edges pulse red (intensity visual)
- **Weather:** **Heavy Rain** 🌧️ (visual rain drops, faster ball descent - REAL MECHANIC)
- **Cauris:** 55 base, +13 per star

#### **1-10: PORT-BOUËT** (Score: 4000)
- **Location:** Quartier Port-Bouët
- **Unlock:** Complete 1-9
- **Members:** All Three ⚽👤💪
- **Objective:** Score 4000 (Stars: 4000 / 5500 / 7500)
- **Speed:** 1.1x TIDE_SYSTEM (wave-based: 0.9x ↔ 1.3x every 10s)
- **Pattern:** Double
- **Duration:** 90s
- **Teaching:** Rhythm adaptation (tides)
- **Signature Moment:** Tide change shows ocean wave animation sweeping screen
- **Weather:** **Tide System** 🌊 (speed oscillates, mimics ocean waves)
- **Cauris:** 60 base, +15 per star

---

### **ZONE 3: MASTERY (1-11 to 1-15) - "L'Épreuve du Griot"**

#### **1-11: BINGERVILLE** (Combo: 15)
- **Location:** Quartier Bingerville
- **Unlock:** Complete 1-10
- **Members:** All Three ⚽👤💪
- **Objective:** Reach 15 combo (Stars: 15 / 20 / 25)
- **Speed:** 1.0x PROGRESSIVE
- **Pattern:** Burst (rapid-fire, tests combo maintenance)
- **Duration:** 90s
- **Teaching:** Sustained combos under pressure
- **Signature Moment:** At x10 combo, Mariam's animation changes (confident pose)
- **Weather:** **Light Wind** 🌬️ (balls drift, combo challenge)
- **Cauris:** 65 base, +15 per star

#### **1-12: GRAND-BASSAM** (Perfect: 15)
- **Location:** Grand-Bassam (historic beach town)
- **Unlock:** Complete 1-11
- **Members:** All Three ⚽👤💪
- **Objective:** 15 perfect hits (Stars: 15 / 20 / 25)
- **Speed:** 0.95x CONSTANT (slower for precision)
- **Pattern:** PingPong (predictable for timing practice)
- **Duration:** 90s
- **Teaching:** Perfect timing windows
- **Signature Moment:** Every perfect hit shows golden ring effect + chime
- **Weather:** **Sunset Glow** 🌅 (warm colors, calming aesthetic)
- **Cauris:** 65 base, +16 per star

#### **1-13: BANCO** (Perfect: 20)
- **Location:** Forêt du Banco (jungle setting)
- **Unlock:** Complete 1-12
- **Members:** All Three ⚽👤💪
- **Objective:** 20 perfect hits (Stars: 20 / 30 / 40)
- **Speed:** 1.1x CONSTANT
- **Pattern:** Random
- **Duration:** 100s
- **Teaching:** Precision at higher speed
- **Signature Moment:** Forest ambience intensifies at 15 perfects (birds chirping)
- **Weather:** **Jungle Heat** 🌴 (shimmering heat waves, visual distraction)
- **Cauris:** 70 base, +17 per star

#### **1-14: ZONE 4** (Score: 6000)
- **Location:** Zone 4 (modern business district)
- **Unlock:** Complete 1-13
- **Members:** All Three ⚽👤💪
- **Objective:** Score 6000 (Stars: 6000 / 8500 / 11000)
- **Speed:** 1.2x FAST_AGGRESSIVE
- **Pattern:** Double (high-pressure multi-target)
- **Duration:** 100s
- **Teaching:** High-speed scoring
- **Signature Moment:** At 4000 points, screen flashes white + "Griot Mode Ready!" (but doesn't activate)
- **Weather:** **City Lights** 🌃 (neon lights, high energy)
- **Cauris:** 75 base, +18 per star

#### **1-15: PLATEAU DOKUI** (Survival: 60s + "Eye of Storm")
- **Location:** Plateau Dokui (elevated plateau)
- **Unlock:** Complete 1-14
- **Members:** All Three ⚽👤💪
- **Objective:** Survive 60s (Stars: 60s / 75s / 90s)
- **Speed:** 1.1x CONSTANT (calm before boss)
- **Pattern:** Silence (no stars, pure survival - introduces mechanic)
- **Duration:** 90s max
- **Teaching:** Focus without star distractions
- **Signature Moment:** Silent pattern = no stars spawn, eerie calm (strategic break)
- **Weather:** **Fog** 🌫️ (reduced visibility, ominous atmosphere)
- **Cauris:** 70 base, +17 per star
- **Note:** This is the "calm before the storm" - intentionally easier to prepare for boss

---

### **ZONE 4: BOSS (1-16) - "Le Pont HKB"**

#### **1-16: PONT HKB** (Boss: 120s Gauntlet)
- **Location:** Pont Houphouët-Boigny (iconic bridge)
- **Unlock:** Complete 1-15
- **Members:** All Three ⚽👤💪
- **Objective:** Survive 120s (Stars: 60s / 90s / 120s)
- **Speed:** 1.3x TIDE_SYSTEM (oscillates 1.1x ↔ 1.5x every 15s)
- **Pattern:** Burst → Double → Random (changes every 30s)
- **Duration:** 120s
- **Teaching:** Mastery of all mechanics
- **Signature Moments:**
  - **0-30s:** Burst pattern + calm music (intro)
  - **30-60s:** Double pattern + speed increase + wind starts
  - **60-90s:** Random pattern + rain starts + combo counter flashes (danger)
  - **90-120s:** ALL WEATHER ACTIVE + fastest speed + triumphant music crescendo
- **Weather Progression:**
  - 0-30s: Clear
  - 30-60s: Wind 🌬️
  - 60-90s: Wind + Rain 🌧️
  - 90-120s: Wind + Rain + Tide 🌊 (chaos mode)
- **Victory:** Fireworks animation + "Monde 1 Terminé ! 🎉" message
- **Cauris:** 100 base, +25 per star

---

## 🆕 NEW MECHANICS TO IMPLEMENT

### 1. **Member Unlock System** (Critical)

**Current State:** All 3 members active from start.

**Proposed:**
```csharp
// In LevelData.cs
public bool piedUnlocked = true;  // Always available
public bool teteUnlocked = false; // Unlocks at 1-4
public bool epauleUnlocked = false; // Unlocks at 1-6

// In LevelManager.cs
public static bool IsHeadUnlocked()
{
    return PlayerProgress.GetLevelStars("1-3") > 0; // Unlocked after completing 1-3
}

public static bool IsShoulderUnlocked()
{
    return PlayerProgress.GetLevelStars("1-5") > 0; // Unlocked after completing 1-5
}
```

**UI Changes:**
- Locked members show padlock icon on member blocks
- Unlock triggers full-screen animation: "Nouveau membre débloqué : Tête ! 👤"
- WorldMap shows lock icon on member portraits

---

### 2. **Weather/Environmental Modifiers** (High Priority)

Adds visual variety + gameplay impact.

**Implemented Modifiers:**

#### **🌬️ WIND (Levels 1-7, 1-11, 1-16)**
- **Visual:** Leaves/dust particles blow across screen
- **Gameplay:** Balls drift left/right by 5-10% (subtle lateral movement)
- **Implementation:** Add `Vector2 windForce` in `BallController`, apply in `FixedUpdate()`

#### **🌧️ RAIN (Levels 1-9, 1-16)**
- **Visual:** Rain particle system (animated drops)
- **Gameplay:** Balls fall 10% faster (gravity multiplier 1.1x)
- **Implementation:** Modify `Physics2D.gravity.y` when rain active

#### **🌊 TIDE (Levels 1-10, 1-16)**
- **Visual:** Blue wave animation sweeps screen every 10s
- **Gameplay:** Speed oscillates (0.9x ↔ 1.3x) in 10s cycles
- **Implementation:** Already exists as `SpeedType.TideSystem` in `DifficultyManager`

#### **🌫️ FOG (Level 1-15)**
- **Visual:** Gray overlay (alpha 0.3), reduced contrast
- **Gameplay:** Ball visibility slightly reduced (ominous feel, no mechanical change)
- **Implementation:** Add `CanvasGroup` with alpha fade on GameplayCanvas

#### **🌅 SUNSET (Level 1-12)**
- **Visual:** Warm color grading (orange/pink tint)
- **Gameplay:** None (purely aesthetic, calming effect)
- **Implementation:** Post-processing color adjustment

#### **🌃 CITY LIGHTS (Level 1-14)**
- **Visual:** Neon glow effects on UI, pulsing lights
- **Gameplay:** None (high-energy aesthetic)
- **Implementation:** Add `Bloom` post-processing + UI glow shaders

**New Script:** `EnvironmentController.cs`
```csharp
namespace MariamJongle.Systems
{
    public enum WeatherType { None, Wind, Rain, Tide, Fog, Sunset, CityLights }

    public class EnvironmentController : MonoBehaviour
    {
        public void SetWeather(WeatherType weather, float intensity = 1f)
        {
            // Activate particle systems, modify physics, adjust post-processing
        }
    }
}
```

---

### 3. **Signature Moment System** (Medium Priority)

Every level needs a memorable peak (climax).

**Implementation:**
```csharp
// In LevelData.cs
[System.Serializable]
public class SignatureMoment
{
    public float triggerTime; // e.g., 45s into level
    public SignatureMomentType type;
    public string message; // Optional on-screen text
}

public enum SignatureMomentType
{
    None,
    SpeedBoost,      // Sudden speed increase
    SlowMotion,      // 0.5x time for 2s
    ScreenShake,     // Intense shake
    ComboFlash,      // Visual explosion
    WeatherChange,   // Switch weather mid-level
    AudioCue         // Crowd cheer, music drop, etc.
}
```

**Examples:**
- **1-5 (Marcory):** At 3 perfect hits in a row → trigger 0.5s slow-motion
- **1-9 (Koumassi):** At 45s → screen edges pulse red (intensity warning)
- **1-16 (Boss):** At 30s/60s/90s → pattern + weather changes (multi-phase boss)

---

### 4. **Dynamic Star Thresholds** (Low Priority)

**Current:** Star thresholds are 1.5x - 2.0x apart (tight).

**Proposed Widening (Late-Game):**
- **1-1 to 1-10:** Keep 1.5x - 2.0x (accessible)
- **1-11 to 1-15:** Widen to 2.0x - 2.5x (reward mastery)
- **1-16 (Boss):** 1.5x / 2.5x / 3.0x (60s / 90s / 120s = heroic achievement)

**Example Adjustments:**
- **1-13:** 20 / 30 / 40 → **20 / 35 / 50** (2.5x)
- **1-14:** 6000 / 8500 / 11000 → **6000 / 9000 / 13000** (2.16x)
- **1-15:** 60 / 75 / 90 → **60 / 80 / 100** (1.67x - intentionally easier before boss)

---

### 5. **Pattern Variety Expansion** (Low Priority)

**Current Patterns (7):**
- Random, Sequence, PingPong, Double, Burst, Stairs, Silence

**Proposed New Patterns (Optional for World 2+):**
- **Spiral:** Stars spawn in circular pattern (visual spectacle)
- **Zigzag:** Alternating high-low-high (tests shoulder/foot switching)
- **Cascade:** Waterfall of stars from top (rapid-fire)
- **Mirror:** Symmetrical left-right spawns (aesthetic harmony)

---

## 📅 IMPLEMENTATION ROADMAP

### **PHASE 1: CRITICAL FIXES (Week 1)** 🔴

**Goal:** Fix game-breaking issues, add missing tutorial levels.

#### Tasks:
1. **Fix Level 1-15 Undefined Pattern**
   - Change `starPattern` from Custom(5) to `Pattern_Silence` (GUID: `d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8a0`)
   - Test in Unity to confirm load success

2. **Create Tutorial Levels 1-1 to 1-5**
   - Create 5 new LevelData assets with specs above
   - Create 5 new Objective assets (Score, Survival, Member, Combo)
   - Update LevelDatabase to include new levels
   - Set `piedEnabled=true`, `teteEnabled=false`, `epauleEnabled=false` for 1-1 to 1-3

3. **Implement Member Unlock System**
   - Add unlock checks in `LevelManager.LoadLevel()`
   - Add UI lock icons on member blocks when locked
   - Add unlock popup animation ("Nouveau membre débloqué!")
   - Test progression: 1-1 (foot only) → 1-4 (head unlocked) → 1-6 (shoulder unlocked)

**Deliverables:**
- ✅ Level 1-15 loads without crash
- ✅ Levels 1-1 to 1-5 playable
- ✅ Member unlocks work correctly

**Testing Checklist:**
- [ ] Start new game → only foot active in 1-1
- [ ] Complete 1-3 → head unlocks for 1-4
- [ ] Complete 1-5 → shoulder unlocks for 1-6
- [ ] Level 1-15 loads Pattern_Silence correctly

---

### **PHASE 2: OBJECTIVE REBALANCING (Week 2)** 🟡

**Goal:** Diversify objectives, reduce Score dominance.

#### Tasks:
1. **Audit Current Objectives**
   - Review 1-6 to 1-16 objectives
   - Identify redundant Score levels

2. **Rebalance Objectives (Target Distribution)**
   - **Score:** 5 levels (1-5, 1-7, 1-8, 1-10, 1-14)
   - **Survival:** 3 levels (1-2, 1-9, 1-15, 1-16)
   - **Combo:** 2 levels (1-4, 1-11)
   - **Member:** 2 levels (1-3, 1-6)
   - **Perfect:** 2 levels (1-12, 1-13)
   - **Boss:** 1 level (1-16)

3. **Update Existing Levels**
   - Change 1-12 from Score to Perfect (create `Obj_1_12_Perfect15.asset`)
   - Verify objective targets align with difficulty curve

**Deliverables:**
- ✅ Objective distribution matches target
- ✅ No two consecutive levels have same objective type

**Testing Checklist:**
- [ ] Play 1-6 to 1-16 → each level feels distinct
- [ ] Perfect objective shows correct UI ("15 Perfects" counter)
- [ ] Member objective tracks specific member hits

---

### **PHASE 3: ENVIRONMENTAL MODIFIERS (Week 3)** 🟢

**Goal:** Add visual variety and gameplay modifiers.

#### Tasks:
1. **Create EnvironmentController.cs**
   - Implement weather types: Wind, Rain, Tide, Fog, Sunset, CityLights
   - Add particle systems for Wind (leaves) and Rain (drops)
   - Add post-processing for Fog (alpha overlay), Sunset (color grading), CityLights (bloom)

2. **Integrate with Existing Systems**
   - Extend `EnvironmentData.cs` to include `WeatherType weatherEffect`
   - Modify `BallController` to apply wind drift (`windForce` vector)
   - Modify `DifficultyManager` to support Rain gravity multiplier

3. **Apply Weather to Levels**
   - 1-7: Wind 🌬️
   - 1-9: Rain 🌧️
   - 1-10: Tide 🌊
   - 1-11: Wind 🌬️
   - 1-12: Sunset 🌅
   - 1-13: Jungle Heat 🌴 (reuse Fog visuals)
   - 1-14: City Lights 🌃
   - 1-15: Fog 🌫️
   - 1-16: Wind + Rain + Tide (progressive)

**Deliverables:**
- ✅ 8 levels have unique weather effects
- ✅ Weather impacts gameplay (Wind drift, Rain gravity) or aesthetics

**Testing Checklist:**
- [ ] 1-7 shows wind particles + ball drifts left/right
- [ ] 1-9 shows rain + balls fall slightly faster
- [ ] 1-16 weather changes at 30s/60s/90s marks
- [ ] Performance: 60 FPS maintained on mobile with weather active

---

### **PHASE 4: SIGNATURE MOMENTS (Week 4)** 🟢

**Goal:** Add memorable peaks to each level.

#### Tasks:
1. **Design Signature Moments**
   - Define trigger conditions per level (time, score, combo, etc.)
   - Create `SignatureMoment` data structure in `LevelData.cs`

2. **Implement Moment Types**
   - **SlowMotion:** `Time.timeScale = 0.5f` for 0.5s
   - **ScreenShake:** Intense `CameraShake` (0.15 intensity, 0.3s)
   - **ComboFlash:** Screen edge glow + particle burst
   - **AudioCue:** Play crowd cheer / music drop

3. **Apply to Key Levels**
   - 1-5: Slow-motion on 3x perfect chain
   - 1-9: Red pulse at 45s mark
   - 1-14: White flash + "Griot Mode Ready!" at 4000 points
   - 1-16: Multi-phase changes at 30s/60s/90s

**Deliverables:**
- ✅ 4+ levels have signature moments
- ✅ Moments are noticeable but don't disrupt gameplay

**Testing Checklist:**
- [ ] 1-5 slow-motion triggers on 3x perfect (feels cinematic)
- [ ] 1-9 red pulse at 45s (feels tense)
- [ ] 1-16 phase changes are visually distinct

---

### **PHASE 5: POLISH & TUNING (Week 5)** ✨

**Goal:** Fine-tune difficulty curve, star thresholds, feedback.

#### Tasks:
1. **Widen Star Thresholds (1-11 to 1-16)**
   - Adjust to 2.0x - 2.5x ratios
   - Test 3-star achievability (should require skill, not luck)

2. **Speed Multiplier Tuning**
   - Test perceptibility: Is 1.0x vs 1.1x noticeable?
   - Consider widening range: 0.8x (tutorial) to 1.5x (boss climax)

3. **Audio Feedback**
   - Add unique SFX for first shoulder hit (1-6)
   - Add crowd cheer at mid-points (1-7, 1-9, 1-14)
   - Add golden chime for perfect hits (1-12, 1-13)

4. **Playtesting**
   - 10+ test runs per level
   - Gather feedback: Is progression clear? Are levels memorable?

**Deliverables:**
- ✅ All 16 levels polished and balanced
- ✅ Difficulty curve validated by playtesting

**Testing Checklist:**
- [ ] Can complete 1-1 to 1-5 without instructions (show, don't tell)
- [ ] Each level feels distinct (no two levels blur together)
- [ ] 1-star achievable by casual players, 3-star by skilled players
- [ ] Boss (1-16) feels epic and challenging

---

## 📈 SUCCESS METRICS

### Quantitative Goals:
- **Tutorial Completion Rate:** 90%+ complete 1-1 to 1-5 (good onboarding)
- **Level Variety:** No more than 2 consecutive levels with same objective
- **Star Distribution:**
  - 1-star: 80%+ players achieve
  - 2-star: 50%+ players achieve
  - 3-star: 20%+ players achieve (mastery tier)
- **Boss Completion Rate:** 60%+ complete 1-16 with 1+ stars

### Qualitative Goals:
- **"Every level feels different"** - Distinct visual/audio identity per level
- **"I know what to do without being told"** - Intuitive progression
- **"I want to replay for 3 stars"** - Mastery is rewarding, not frustrating
- **"The boss feels epic"** - 1-16 is a satisfying climax

---

## 🔧 TECHNICAL IMPLEMENTATION NOTES

### New Scripts Required:
1. **`EnvironmentController.cs`** (Systems/)
   - Manages weather/environmental effects
   - Hooks into `LevelManager.LoadLevel()`

2. **`SignatureMomentController.cs`** (Systems/)
   - Triggers special events mid-level
   - Listens to time, score, combo events

3. **`MemberUnlockUI.cs`** (UI/)
   - Full-screen popup animation for unlocks
   - Lock icon overlay on locked member blocks

### Modified Scripts:
1. **`LevelData.cs`**
   - Add `SignatureMoment[] signatureMoments`
   - Add `WeatherType weatherEffect` (if not in EnvironmentData)

2. **`LevelManager.cs`**
   - Add `CheckMemberUnlocks()` on level load
   - Disable locked member GameObjects

3. **`BallController.cs`**
   - Add `Vector2 windForce` for wind drift
   - Apply in `FixedUpdate()` if Wind active

4. **`DifficultyManager.cs`**
   - Add `float gravityMultiplier` for Rain
   - Modify `Physics2D.gravity.y` when Rain active

5. **`PlayerProgress.cs`**
   - Add `IsHeadUnlocked()` and `IsShoulderUnlocked()` static methods

### Asset Creation:
- **5 new LevelData assets** (1-1 to 1-5)
- **5 new Objective assets** (for tutorial levels)
- **Weather particle systems** (Wind leaves, Rain drops)
- **Unlock animation prefab** (full-screen popup)
- **Signature moment VFX** (glow, flash, shake)

---

## 🎨 VISUAL IDENTITY PER LEVEL (Reference for Artists)

| Level | Location | Time of Day | Weather | Color Palette | Vibe |
|-------|----------|-------------|---------|---------------|------|
| 1-1 | Plateau | Morning | Clear | Warm yellows, bright | Welcoming, gentle |
| 1-2 | Adjamé | Midday | Clear | Vibrant oranges, bustling | Energetic, crowded |
| 1-3 | Treichville | Afternoon | Clear | Blue-grey, urban | Modern, focused |
| 1-4 | Cocody | Late Afternoon | Clear | Green, upscale | Elegant, residential |
| 1-5 | Marcory | Evening | Clear | Purple-orange sunset | Triumphant, finale |
| 1-6 | Yopougon | Day | Clear | Red roofs, working-class | Grounded, authentic |
| 1-7 | Abobo | Day | Wind 🌬️ | Dusty browns, industrial | Gritty, intense |
| 1-8 | Riviera | Dusk | Clear | Cool blues, modern | Calm, sophisticated |
| 1-9 | Koumassi | Night | Rain 🌧️ | Dark, neon reflections | Tense, dramatic |
| 1-10 | Port-Bouët | Day | Tide 🌊 | Ocean blues, sandy | Coastal, rhythmic |
| 1-11 | Bingerville | Morning | Wind 🌬️ | Soft greens, colonial | Historic, breezy |
| 1-12 | Grand-Bassam | Sunset | Sunset 🌅 | Golden hour, beach | Serene, beautiful |
| 1-13 | Banco | Day | Jungle Heat 🌴 | Deep greens, humid | Mysterious, primal |
| 1-14 | Zone 4 | Night | City Lights 🌃 | Neon purples, skyscrapers | Futuristic, high-energy |
| 1-15 | Plateau Dokui | Dusk | Fog 🌫️ | Grey, ominous | Calm, foreboding |
| 1-16 | Pont HKB | Stormy Night | All Weather | Dark → Fireworks | Epic, climactic |

---

## 💬 LOCALIZATION STRINGS (FR/EN)

Add to `LocalizationManager.cs`:

```csharp
// Member unlock messages
{ "unlock_head_title", new Dictionary<string, string> {
    { "fr", "Nouveau Membre Débloqué !" },
    { "en", "New Member Unlocked!" }
}},
{ "unlock_head_body", new Dictionary<string, string> {
    { "fr", "Vous pouvez maintenant jongler avec la tête ! 👤" },
    { "en", "You can now juggle with your head! 👤" }
}},
{ "unlock_shoulder_title", new Dictionary<string, string> {
    { "fr", "Nouveau Membre Débloqué !" },
    { "en", "New Member Unlocked!" }
}},
{ "unlock_shoulder_body", new Dictionary<string, string> {
    { "fr", "Vous pouvez maintenant jongler avec l'épaule ! 💪" },
    { "en", "You can now juggle with your shoulder! 💪" }
}},

// Signature moment messages
{ "signature_griot_ready", new Dictionary<string, string> {
    { "fr", "Mode Griot Prêt !" },
    { "en", "Griot Mode Ready!" }
}},
{ "signature_halfway", new Dictionary<string, string> {
    { "fr", "À mi-chemin !" },
    { "en", "Halfway There!" }
}},

// Boss phase messages
{ "boss_phase_2", new Dictionary<string, string> {
    { "fr", "Le vent se lève..." },
    { "en", "The wind rises..." }
}},
{ "boss_phase_3", new Dictionary<string, string> {
    { "fr", "La pluie commence !" },
    { "en", "The rain begins!" }
}},
{ "boss_phase_4", new Dictionary<string, string> {
    { "fr", "Tenez bon !!" },
    { "en", "Hold on!!" }
}},
{ "boss_victory", new Dictionary<string, string> {
    { "fr", "Monde 1 Terminé ! 🎉" },
    { "en", "World 1 Complete! 🎉" }
}}
```

---

## 📝 FINAL NOTES & PHILOSOPHY

### Design Principles Applied:

1. **Progressive Disclosure:** Introduce one mechanic at a time (foot → head → shoulder).
2. **Mastery Curve:** Easy to learn (1-1), hard to master (1-16 3-star).
3. **Variety is Engagement:** No two levels feel identical (objectives, weather, moments).
4. **Feedback Loops:** Every action has clear feedback (visual, audio, haptic).
5. **Respect Player Time:** Levels are 45-120s, retries are instant, no artificial gating.

### Why This Works:

- **Tutorial (1-1 to 1-5):** Players learn by doing, not reading. Single-member focus reduces cognitive load.
- **Expansion (1-6 to 1-10):** Gradual complexity increase. Weather adds visual variety without overwhelming.
- **Mastery (1-11 to 1-15):** Challenges specific skills (combos, perfects, endurance). Eye-of-storm break (1-15) prevents fatigue.
- **Boss (1-16):** Combines ALL mechanics in a 120s gauntlet. Multi-phase structure creates narrative arc (calm → storm → triumph).

### Inspirations:
- **Geometry Dash:** One-button simplicity, instant retry, memorable moments.
- **Beat Saber:** Music-driven rhythm, visual spectacle, flow state.
- **Fruit Ninja:** Tactile satisfaction, clear feedback, arcade fun.
- **Celeste:** Precise difficulty curve, mastery rewarding, "one more try" loop.

---

## ✅ READY FOR IMPLEMENTATION

This plan is:
- ✅ **Actionable:** Each phase has clear tasks
- ✅ **Testable:** Success metrics defined
- ✅ **Scalable:** Foundation for Worlds 2-6
- ✅ **Player-Centric:** Focused on engagement, not complexity

**Next Step:** Review plan → Approve → Begin Phase 1 (Critical Fixes).

---

**Plan created by:** Claude Sonnet 4.5
**For:** Mariam Jongle (Unity 6 Mobile Rhythm/Arcade Game)
**Theme:** Ivorian Culture (Ultimes Griots Universe) + Coupé-Décalé Music

🎵 *"Dans le rythme d'Abidjan, chaque niveau raconte une histoire."* 🎵
