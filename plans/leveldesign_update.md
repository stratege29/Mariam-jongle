# MARIAM JONGLE - WORLD 1: ABIDJAN
## Rhythm-First Level Design Plan (REVISED v2.0)

**Version:** 2.0 (Rhythm-Focused)
**Date:** 2026-02-11
**Status:** APPROVED - Ready for Implementation

---

## 🎵 DESIGN PHILOSOPHY SHIFT

### FROM (v1.0):
❌ Survival-focused arcade with weak differentiation
❌ Weather effects without musical purpose
❌ 5-level tutorial that drags
❌ Combos as side mechanic

### TO (v2.0):
✅ **Rhythm-driven flow state machine**
✅ Every star spawn is a **BEAT**
✅ Combos are **MUSICAL PHRASES**
✅ Levels are **SONGS**

---

## 🎹 CORE PRINCIPLE

> **"In Mariam Jongle, you don't play a game — you play an instrument."**

Each button press is a note. Each combo is a phrase. Each level is a composition. The player isn't surviving — they're performing.

---

## 📊 BPM TEMPO ZONES (3 Acts)

### 🌅 **ACT 1: APPRENTICE GROOVE (Levels 1-5) - 90 BPM**
- **Musical Feel:** Learning the beat, establishing foundation
- **Star Sync:** Every 4 beats (2.67s intervals)
- **Goal:** Build muscle memory, unlock x5/x10 combos
- **Levels:** 1-1 (Plateau), 1-2 (Adjamé), 1-3 (Treichville), 1-4 (Marcory), 1-5 (Attécoubé)

### 🌆 **ACT 2: URBAN RHYTHM (Levels 6-12) - 120 BPM**
- **Musical Feel:** Coupé-Décalé energy, syncopation, improvisation
- **Star Sync:** Every 2-3 beats (1.0-1.5s intervals)
- **Goal:** Master combo chains, explore constraints, hit x15/x20
- **Levels:** 1-6 (Yopougon), 1-7 (Abobo), 1-8 (Riviera), 1-9 (Koumassi), 1-10 (Port-Bouët), 1-11 (Bingerville), 1-12 (Grand-Bassam)

### 🌃 **ACT 3: FESTIVAL HEAT (Levels 13-16) - 150 BPM**
- **Musical Feel:** Frenetic celebration, virtuoso performance
- **Star Sync:** Every 1-2 beats (0.64-0.96s intervals)
- **Goal:** Endurance, perfect timing, unlock x30 Griot Mode
- **Levels:** 1-13 (Banco), 1-14 (Zone 4), 1-15 (Plateau Dokui), 1-16 (Pont HKB BOSS)

---

## 🎼 PATTERN-TO-MUSIC MAPPING

| Pattern | Musical Identity | Feel | Synced To | Example |
|---------|------------------|------|-----------|---------|
| **Random** | Jazz improvisation | Unpredictable, swinging | Free time | Saxophone solo |
| **Sequence** | Metronome/ostinato | Reliable, hypnotic | 4/4 strict | Bass drum loop |
| **PingPong** | Call-and-response | Conversational | Back-and-forth | Talking drums |
| **Double** | Polyrhythm | Complex layers | 2 simultaneous | Djembe + dundun |
| **Burst** | Drum fill/crescendo | Explosive climax | Rapid 16ths | Tam-tam rolls |
| **Stairs** | Musical scale | Melodic, ascending | Do-re-mi | Balafon run |
| **Silence** | Rest/fermata | Anticipation, dread | Held breath | Dramatic pause |

---

## 📋 COMPLETE LEVEL BREAKDOWN (16 Levels)

---

### **ACT 1: APPRENTICE GROOVE (90 BPM)**

---

#### **1-1: PLATEAU - "First Steps"**
**📍 Location:** Plateau (Mariam's neighborhood)
**🎵 Musical Character:** Metronome tutorial - pure 4/4 time
**🎹 BPM:** 90 | **🎨 Pattern:** Sequence (Pied only) | **🎯 Objective:** Member (30 Pied hits)

**⏱️ Star Sync:** Every 4 beats (2.67s) - predictable as a heartbeat
**⚡ Speed:** 1.0x constant | **⏳ Duration:** ~45 seconds
**🚫 Constraints:** Tete + Epaule LOCKED (only Pied active)

**Gameplay Flow:**
- Only Pied bar drains
- Stars appear on Pied every 2.67s exactly
- No combo rewards yet (pure focus on timing)
- Visual metronome overlay synced to 90 BPM
- Tutorial message: "Tap Pied when the star appears!"

**⭐ Star Thresholds:** 1★ = 15 hits | 2★ = 25 hits | 3★ = 30 hits
**💰 Cauris:** 20 base + 30 bonus = 50 max

**Why This Works:**
Single-limb focus removes complexity. The 4-beat cycle (2.67s) matches natural counting "1-2-3-4". Players internalize the tempo viscerally without thinking.

---

#### **1-2: ADJAMÉ - "Two-Step"**
**📍 Location:** Adjamé Market
**🎵 Musical Character:** Call-and-response between Pied & Tete
**🎹 BPM:** 90 | **🎨 Pattern:** PingPong | **🎯 Objective:** Score (1000 pts)

**⏱️ Star Sync:** Alternating Pied/Tete every 4 beats (L-R-L-R groove)
**⚡ Speed:** 1.0x constant | **⏳ Duration:** 60 seconds
**🚫 Constraints:** Epaule locked

**Gameplay Flow:**
- Pied star → 2.67s → Tete star → 2.67s → repeat
- Introduces "conversation" between limbs
- **First combo milestone: x5 = cauris rain** (visual + audio reward)
- Tutorial: "Alternate between Pied and Tete for combos!"

**⭐ Star Thresholds:** 1★ = 800 | 2★ = 1200 | 3★ = 1500
**💰 Cauris:** 20 + 30 = 50

**Why This Works:**
PingPong creates predictable LEFT-RIGHT rhythm. Players anticipate next hit, building flow state. First taste of combo x5 (cauris rain) hooks reward loop.

---

#### **1-3: TREICHVILLE - "Triple Threat"**
**📍 Location:** Treichville Arts District
**🎵 Musical Character:** Ascending scale (Pied→Tete→Epaule loop)
**🎹 BPM:** 90 | **🎨 Pattern:** Stairs | **🎯 Objective:** Combo (10 stars collected)

**⏱️ Star Sync:** Pied(4 beats)→Tete(4 beats)→Epaule(4 beats) ascending cycle
**⚡ Speed:** 1.0x constant | **⏳ Duration:** 70 seconds
**🚫 Constraints:** All enabled (ÉPAULE UNLOCKS HERE!)

**Gameplay Flow:**
- Low→Medium→High pattern (like musical scale: do-re-mi)
- All three bars active for first time
- Goal: maintain 10-star combo (teaches patience)
- **Combo x10 = full bar refill** (major survival reward)
- Unlock message: "Nouveau membre débloqué : Épaule ! 💪"

**⭐ Star Thresholds:** 1★ = 8 stars | 2★ = 12 stars | 3★ = 15 stars
**💰 Cauris:** 25 + 30 = 55

**Why This Works:**
Stairs pattern has melodic quality. Players hear "do-re-mi" in their minds. Combo-focused objective teaches VALUE of chain maintenance over raw speed. Unlocking Épaule = progression payoff.

---

#### **1-4: MARCORY - "Improvisation"**
**📍 Location:** Marcory Residential
**🎵 Musical Character:** Jazz improv - unpredictable but swinging
**🎹 BPM:** 90 | **🎨 Pattern:** Random | **🎯 Objective:** Score (1500 pts)

**⏱️ Star Sync:** Every 3-4 beats, randomized member (1.8-2.67s)
**⚡ Speed:** 1.0x → 1.2x progressive | **⏳ Duration:** 75 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- First unpredictable pattern (tests adaptability)
- First speed ramp (1.0x→1.2x over 75s)
- Encourages "reading" bar states, not just star positions
- **Combo x15 = slowdown** (first tactical power-up)
- Tutorial: "Stay flexible - read the bars, not just the stars!"

**⭐ Star Thresholds:** 1★ = 1200 | 2★ = 1800 | 3★ = 2400
**💰 Cauris:** 25 + 30 = 55

**Why This Works:**
Random pattern forces active attention vs. pattern memorization. Speed ramp introduces tension arc. Slowdown (x15) teaches strategic combo building, not just reflex.

---

#### **1-5: ATTÉCOUBÉ - "Syncopation"**
**📍 Location:** Attécoubé Hills
**🎵 Musical Character:** Off-beat accents (Double stars = polyrhythm)
**🎹 BPM:** 90 | **🎨 Pattern:** Double | **🎯 Objective:** Survival (90 sec)

**⏱️ Star Sync:** Two simultaneous stars every 6 beats (4s apart)
**⚡ Speed:** 1.0x → 1.3x progressive | **⏳ Duration:** 90 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- First multi-star challenge (two members light up simultaneously)
- Tests coordination under pressure
- Long survival = first endurance test
- **Combo x20 = Fever Mode** (x2 points for 10s)
- Tutorial: "Hit both at once! Build to x20 for Fever!"

**⭐ Star Thresholds:** 1★ = 60s | 2★ = 75s | 3★ = 90s
**💰 Cauris:** 30 + 30 = 60

**Why This Works:**
Double stars create "thick" texture like polyrhythm. Survival objective shifts focus from score to stamina. Act 1 finale, prepares for tempo jump to 120 BPM.

---

### **ACT 2: URBAN RHYTHM (120 BPM)**

**🎵 Music Transition:** Crossfade to 120 BPM Coupé-Décalé track (33% faster!)

---

#### **1-6: YOPOUGON - "Footwork Challenge"**
**📍 Location:** Yopougon (largest suburb)
**🎵 Musical Character:** Driving foot rhythm (constant Pied emphasis)
**🎹 BPM:** 120 | **🎨 Pattern:** Sequence (heavy Pied bias) | **🎯 Objective:** Member (30 Pied hits)

**⏱️ Star Sync:** Every 3 beats (1.5s) - faster tempo introduction
**⚡ Speed:** 1.2x constant | **⏳ Duration:** 60 seconds
**🚫 Constraints:** Stars favor Pied (70% Pied, 30% Tete/Epaule)

**Gameplay Flow:**
- **TEMPO JUMP: 90→120 BPM** (33% faster, visceral shock!)
- Focus on Pied builds "kick drum" foundation
- Other limbs remain active (prevents tunnel vision)
- First constraint challenge (member-specific pressure)

**⭐ Star Thresholds:** 1★ = 20 | 2★ = 25 | 3★ = 30 Pied hits
**💰 Cauris:** 30 + 30 = 60

**Why This Works:**
Tempo jump is IMMEDIATELY felt. 120 BPM energy creates adrenaline rush. Pied-heavy pattern reinforces rhythm foundation while maintaining multi-limb awareness.

---

#### **1-7: ABOBO - "Speed Run"**
**📍 Location:** Abobo Popular Market
**🎵 Musical Character:** Fast sequence sprint
**🎹 BPM:** 120 | **🎨 Pattern:** Sequence (fast cycle) | **🎯 Objective:** Score (2500 pts)

**⏱️ Star Sync:** Every 2 beats (1s) rapid Pied→Tete→Epaule loop
**⚡ Speed:** 1.3x constant | **⏳ Duration:** 70 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- FAST predictable pattern (metronome at 120 BPM)
- Tests reflexes under speed pressure
- Score focus rewards accuracy (Perfect/Clutch timing bonus)
- High combo chains = massive points

**⭐ Star Thresholds:** 1★ = 2000 | 2★ = 3000 | 3★ = 4000
**💰 Cauris:** 30 + 30 = 60

**Why This Works:**
Pure speed test. The 1-second cycle is at edge of human reaction time. Creates adrenaline rush. Rewards players who internalized Act 1 tempo.

---

#### **1-8: RIVIERA - "One-Armed Bandit"**
**📍 Location:** Riviera Palmeraie (upscale)
**🎵 Musical Character:** Handicapped improvisation
**🎹 BPM:** 120 | **🎨 Pattern:** Random | **🎯 Objective:** Score (2000 pts)

**⏱️ Star Sync:** Every 2.5 beats (1.25s) randomized
**⚡ Speed:** 1.2x constant | **⏳ Duration:** 80 seconds
**🚫 Constraints:** **ÉPAULE DISABLED** (Constraint type!)

**Gameplay Flow:**
- First true constraint level (Épaule locked)
- Only Pied + Tete available (limits options)
- Random pattern increases difficulty
- Forces different strategy (can't rely on 3-limb rotation)
- Challenge: "Survive without Épaule!"

**⭐ Star Thresholds:** 1★ = 1500 | 2★ = 2500 | 3★ = 3500
**💰 Cauris:** 35 + 30 = 65

**Why This Works:**
Constraint creates puzzle: "How do I survive with 2 limbs?" Forces mastery of Pied/Tete synergy. Random pattern prevents rote memorization. High skill ceiling.

---

#### **1-9: KOUMASSI - "Endurance Test"**
**📍 Location:** Koumassi Industrial
**🎵 Musical Character:** Marathon groove (steady persistence)
**🎹 BPM:** 120 | **🎨 Pattern:** Sequence (moderate pace) | **🎯 Objective:** Survival (60 sec)

**⏱️ Star Sync:** Every 3 beats (1.5s) steady cycle
**⚡ Speed:** 1.2x → 1.5x progressive ramp | **⏳ Duration:** 60 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- Pure survival focus (ignore score)
- Speed ramps from comfortable → intense
- Predictable pattern helps (but speed escalates)
- **Combo x10 refill becomes CRITICAL** survival tool

**⭐ Star Thresholds:** 1★ = 45s | 2★ = 55s | 3★ = 60s
**💰 Cauris:** 35 + 30 = 65

**Why This Works:**
Survival + speed ramp = mounting tension. Sequence pattern provides foothold. Players learn to USE combo rewards strategically (refill at x10 saves lives).

---

#### **1-10: PORT-BOUËT - "Beach Party"**
**📍 Location:** Port-Bouët Beach
**🎵 Musical Character:** Celebratory burst rhythm (drum fills)
**🎹 BPM:** 120 | **🎨 Pattern:** Burst | **🎯 Objective:** Score (4000 pts)

**⏱️ Star Sync:** Bursts of 5 rapid stars (0.5s apart) then 4s silence, repeat
**⚡ Speed:** 1.3x constant | **⏳ Duration:** 75 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- Burst pattern = 5 stars rapid-fire → pause → repeat
- Mimics drum fills in music (builds/releases tension)
- High score target rewards burst accuracy
- Silence periods allow bar recovery

**⭐ Star Thresholds:** 1★ = 3000 | 2★ = 5000 | 3★ = 6500
**💰 Cauris:** 40 + 30 = 70

**Why This Works:**
Burst pattern has strong musical identity (like crescendo). Alternates intensity/rest. High score ceiling rewards both burst accuracy AND bar management during silence.

---

#### **1-11: BINGERVILLE - "Combo Master"**
**📍 Location:** Bingerville (historic capital)
**🎵 Musical Character:** Chain-building flow state
**🎹 BPM:** 120 | **🎨 Pattern:** Sequence (moderate) | **🎯 Objective:** Combo (15 stars)

**⏱️ Star Sync:** Every 2.5 beats (1.25s) predictable loop
**⚡ Speed:** 1.2x constant | **⏳ Duration:** 90 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- PURE combo challenge (must hit 15-chain)
- Predictable pattern helps build chain
- **Combo x15 = slowdown kicks in** (ironically makes it easier)
- Teaches PATIENCE (resist urge to mash buttons)
- Challenge: "Build the ultimate combo chain!"

**⭐ Star Thresholds:** 1★ = 10 combo | 2★ = 15 combo | 3★ = 20 combo
**💰 Cauris:** 40 + 30 = 70

**Why This Works:**
Combo-only objective shifts mindset from "fast" to "accurate". Sequence pattern provides consistency. Hitting x15 activates slowdown = meta-reward. Zen-like focus state.

---

#### **1-12: GRAND-BASSAM - "Silent Night"**
**📍 Location:** Grand-Bassam (UNESCO site)
**🎵 Musical Character:** Silence and sudden bursts (rest notes in music)
**🎹 BPM:** 120 | **🎨 Pattern:** Silence | **🎯 Objective:** Score (3000 pts)

**⏱️ Star Sync:** 8s silence → 4 rapid stars (0.8s apart) → silence → repeat
**⚡ Speed:** 1.3x constant | **⏳ Duration:** 90 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- Long silence periods (8s no stars = bar pressure builds)
- Sudden 4-star bursts test reaction after waiting
- Mimics musical "rest then attack" phrasing
- Combo maintenance nearly impossible (teaches recovery)
- Challenge: "Master the silence between the notes."

**⭐ Star Thresholds:** 1★ = 2500 | 2★ = 3500 | 3★ = 4500
**💰 Cauris:** 40 + 30 = 70

**Why This Works:**
Silence pattern is psychologically intense (waiting is harder than acting). Bursts after silence test cold start reactions. Musically authentic (rest notes are crucial to rhythm).

---

### **ACT 3: FESTIVAL HEAT (150 BPM)**

**🎵 Music Transition:** EXPLOSIVE crossfade to 150 BPM track (67% faster than Act 1!)

---

#### **1-13: BANCO - "Perfect Form"**
**📍 Location:** Banco National Park
**🎵 Musical Character:** Precision at high tempo (perfectionist etude)
**🎹 BPM:** 150 | **🎨 Pattern:** Sequence (ultra-fast) | **🎯 Objective:** Perfect (20 Perfect hits)

**⏱️ Star Sync:** Every 1.6 beats (0.64s) ultra-fast cycle
**⚡ Speed:** 1.5x constant | **⏳ Duration:** 60 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- **150 BPM SHOCK** (50% faster than Act 1!)
- Objective: hit bars in <20% danger zone (Perfect timing)
- Fast sequence pattern demands anticipation
- Rewards mastery over button mashing
- Challenge: "Quality over quantity - hit Perfects!"

**⭐ Star Thresholds:** 1★ = 15 Perfect | 2★ = 20 Perfect | 3★ = 25 Perfect
**💰 Cauris:** 45 + 30 = 75

**Why This Works:**
Tempo shock creates urgency. Perfect objective forces QUALITY over quantity. Sequence pattern provides rhythm framework. Elite players shine here.

---

#### **1-14: ZONE 4 - "Headless Challenge"**
**📍 Location:** Zone 4 (central business district)
**🎵 Musical Character:** Corporate chaos (no Tete = disoriented)
**🎹 BPM:** 150 | **🎨 Pattern:** Random | **🎯 Objective:** Score (6000 pts)

**⏱️ Star Sync:** Every 1.2-2 beats (0.48-0.8s) chaotic
**⚡ Speed:** 1.5x constant | **⏳ Duration:** 70 seconds
**🚫 Constraints:** **TETE DISABLED** (Constraint type!)

**Gameplay Flow:**
- Tete locked (medium-speed limb removed)
- Forces reliance on Pied (slow) + Épaule (fast)
- Random pattern + constraint = maximum chaos
- High score target demands near-perfection
- Challenge: "No Tete? Adapt or fall!"

**⭐ Star Thresholds:** 1★ = 5000 | 2★ = 7000 | 3★ = 9000
**💰 Cauris:** 50 + 30 = 80

**Why This Works:**
Removing Tete (the balanced middle option) creates strategic dilemma. Random at 150 BPM is brutally hard. Constraint type adds variety. "Headless" theme is memorable.

---

#### **1-15: PLATEAU DOKUI - "Sprint to Survive"**
**📍 Location:** Plateau Dokui (government quarter)
**🎵 Musical Character:** Final exam sprint (all skills tested)
**🎹 BPM:** 150 | **🎨 Pattern:** Double (polyrhythm nightmare) | **🎯 Objective:** Survival (45 sec)

**⏱️ Star Sync:** Two simultaneous stars every 2.4 beats (0.96s)
**⚡ Speed:** 1.5x → 1.8x progressive ramp | **⏳ Duration:** 45 seconds
**🚫 Constraints:** All enabled

**Gameplay Flow:**
- Double stars at 150 BPM = polyrhythmic hell
- Speed ramps to near-max (1.8x)
- Short duration (45s) = intense white-knuckle sprint
- **Combo x20 Fever Mode** is lifeline (if achievable)
- Challenge: "Final exam - survive or repeat!"

**⭐ Star Thresholds:** 1★ = 30s | 2★ = 40s | 3★ = 45s
**💰 Cauris:** 50 + 30 = 80

**Why This Works:**
Double stars create "thick" complexity. Speed ramp + short duration = maximum intensity. Pre-boss warmup. Tests EVERY skill from previous 14 levels.

---

#### **1-16: PONT HKB - "The Griot's Trial" (BOSS)**
**📍 Location:** Pont Houphouët-Boigny (iconic bridge)
**🎵 Musical Character:** Epic multi-movement symphony (ALL patterns)
**🎹 BPM:** 150 | **🎨 Pattern:** ALL 7 (rotates every 15s) | **🎯 Objective:** Boss (Survive 120 sec)

**⏱️ Star Sync:** Pattern-dependent, 8 phases:
- **0-15s:** Sequence (warm-up)
- **15-30s:** Random (chaos)
- **30-45s:** PingPong (call-response)
- **45-60s:** Stairs (melodic)
- **60-75s:** Double (polyrhythm)
- **75-90s:** Burst (drum fills)
- **90-105s:** Silence (tension)
- **105-120s:** ALL PATTERNS MIXED (finale)

**⚡ Speed:** 1.5x → 2.0x progressive ramp (MAXIMUM)
**⏳ Duration:** 120 seconds (longest level)
**🚫 Constraints:** All enabled, NO safety nets

**Gameplay Flow:**
- Multi-phase boss fight (8 pattern chapters)
- Each 15s phase introduces new pattern
- Final 15s (105-120s) = pattern chaos (random mix)
- **Combo x30 = Griot Mode invincibility** (ultimate reward)
- Speed ramps to absolute maximum (2.0x = godmode challenge)
- Victory: Fireworks + "Monde 1 Terminé ! 🎉"

**⭐ Star Thresholds:** 1★ = 60s | 2★ = 90s | 3★ = 120s
**💰 Cauris:** 100 + 50 bonus = 150 (DOUBLE reward!)

**Why This Works:**
Boss structure creates narrative arc. Pattern rotation showcases ALL mechanics. Final phase is pure chaos (emergent difficulty). Surviving 120s at 2.0x speed is LEGENDARY. Unlocking Griot Mode (x30 combo) feels godlike.

---

## 🎯 COMBO MILESTONE TEACHING PROGRESSION

| Milestone | Reward | First Available | Teaching Level | Purpose |
|-----------|--------|----------------|----------------|---------|
| **x5** | Cauris rain | 1-2 | PingPong | Hook reward loop early |
| **x10** | Bar refill | 1-3 | Stairs | Survival tool introduction |
| **x15** | Slowdown 5s | 1-4 | Random | Tactical power-up mastery |
| **x20** | Fever (x2 pts) | 1-5 | Double | High-score optimization |
| **x30** | Griot Mode | 1-16 Boss | ALL patterns | Legendary invincibility |

**Design Philosophy:**
- **Act 1 (90 BPM):** Learn x5/x10 (foundation rewards)
- **Act 2 (120 BPM):** Master x15/x20 (strategic optimization)
- **Act 3 (150 BPM):** Chase x30 (ultimate legend status)

---

## 📐 BPM SYNC MATHEMATICS

### Star Interval Calculation Formula:
**Interval (seconds) = (60 / BPM) × Beats**

| BPM | 1 Beat | 2 Beats | 3 Beats | 4 Beats | 6 Beats |
|-----|--------|---------|---------|---------|---------|
| **90** | 0.67s | 1.33s | 2.00s | **2.67s** ⭐ | 4.00s |
| **120** | 0.50s | **1.00s** ⭐ | **1.50s** ⭐ | 2.00s | 3.00s |
| **150** | 0.40s | **0.80s** ⭐ | 1.20s | **1.60s** ⭐ | 2.40s |

**⭐ = Sweet spot intervals** (not too fast/slow, optimal for human timing)

---

## 📈 INTENSITY PROGRESSION CURVE

```
DIFFICULTY ARC (16 Levels)

10│                                                    ╱╲ BOSS
 9│                                            ╱╲    ╱  ╲
 8│                                    ╱╲    ╱  ╲  ╱    ╲
 7│                            ╱╲    ╱  ╲  ╱    ╲╱      1-16
 6│                    ╱╲    ╱  ╲  ╱    ╲╱
 5│            ╱╲    ╱  ╲  ╱    ╲╱          [150 BPM]
 4│    ╱╲    ╱  ╲  ╱    ╲╱
 3│  ╱  ╲  ╱    ╲╱            [120 BPM]
 2│╱    ╲╱
 1│        [90 BPM]
 0└─────────────────────────────────────────────────────────
   1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16

   🌅 APPRENTICE  │  🌆 URBAN RHYTHM  │  🌃 FESTIVAL HEAT
```

**Key Moments:**
- **1-1 to 1-3:** Gentle ramp (tutorial, unlock members)
- **1-4 to 1-5:** First peak (Act 1 finale, introduce all combos)
- **1-6:** Tempo jump reset (120 BPM shock, visceral energy boost)
- **1-8, 1-14:** Constraint valleys (puzzles break monotony)
- **1-12:** Silence valley (psychological break)
- **1-16:** ABSOLUTE PEAK (boss mountain, all mechanics combined)

---

## 🛠️ IMPLEMENTATION PRIORITY

### ✅ PHASE 1: Fix Critical Issues (Week 1)
1. **Create Levels 1-1, 1-2, 1-3** (tutorial trio)
2. **Fix Level 1-15** (change pattern from undefined to Double)
3. **Update LevelDatabase** to include new levels
4. **Test 90 BPM zone** playability

### ✅ PHASE 2: BPM Integration (Week 2)
1. **Configure MusicController** for 90/120/150 BPM crossfades
2. **Tune StarPatternData intervals** to BPM sweet spots
3. **Test tempo transitions** at level boundaries (1-5→1-6, 1-12→1-13)
4. **Verify star sync** feels musical

### ✅ PHASE 3: Constraint Levels (Week 3)
1. **Implement Level 1-8** (Épaule disabled)
2. **Implement Level 1-14** (Tete disabled)
3. **Test constraint gameplay** balance
4. **Verify UI** shows locked members correctly

### ✅ PHASE 4: Boss Multi-Phase (Week 4)
1. **Create Level 1-16 boss** with 8 pattern phases
2. **Implement pattern rotation** every 15s
3. **Test x30 Griot Mode** unlock (if reachable)
4. **Polish victory sequence** (fireworks, celebration)

### ✅ PHASE 5: Playtesting & Tuning (Week 5)
1. **Full playthrough** 1-1 to 1-16 with fresh eyes
2. **Tune star thresholds** based on real performance
3. **Adjust BPM intervals** if timing feels off
4. **Gather external feedback** from 5+ players

---

## 📊 SUCCESS METRICS

### Quantitative Goals:
- **Tutorial Completion:** 90%+ complete 1-1 to 1-3 (good onboarding)
- **Tempo Awareness:** 70%+ players notice BPM jumps at 1-6 and 1-13
- **Combo Mastery:** 50%+ players hit x15 by level 1-11
- **Boss Completion:** 60%+ complete 1-16 with 1+ stars
- **3-Star Rate:** 1★ = 80%, 2★ = 50%, 3★ = 20% (mastery tier)

### Qualitative Goals:
- **"Every level feels like a different song"** - Distinct musical identity
- **"I'm not just surviving, I'm performing"** - Flow state achieved
- **"The combo system is my instrument"** - Strategic depth understood
- **"The boss felt epic, not frustrating"** - Climax satisfaction

---

## 🎵 FINAL THOUGHTS

### What Makes This Plan Better Than v1.0:

1. **✅ BPM is CENTRAL** - Every level explicitly tied to 90/120/150 BPM
2. **✅ Combos are CORE** - x5/x10/x15/x20/x30 taught progressively
3. **✅ Tutorial is TIGHT** - 3 levels (1-1 to 1-3) vs. 5 in v1.0
4. **✅ Patterns have MUSICAL MEANING** - Sequence = metronome, Burst = fill, etc.
5. **✅ Constraints add VARIETY** - 1-8 (no Épaule), 1-14 (no Tete)
6. **✅ Boss is MULTI-PHASE** - 8 pattern rotations = narrative arc
7. **✅ Flow State is GOAL** - Not just survival, but musical performance

### Why This Will Work:

- **Progressive Disclosure:** One mechanic per level (Pied → Tete → Épaule)
- **Musical Identity:** Each pattern syncs to actual beat structure
- **Combo Hooks:** Rewards (cauris, refill, slowdown, fever) reinforce loop
- **Tempo Shocks:** 90→120→150 BPM creates visceral progression feeling
- **Constraint Puzzles:** Disabled limbs force strategy over reflexes
- **Boss Payoff:** Multi-phase 120s gauntlet is memorable climax

---

## 🚀 READY TO IMPLEMENT

This plan is:
- ✅ **Actionable** - Each level has clear specs
- ✅ **Musical** - BPM sync, pattern identity, combo phrases
- ✅ **Testable** - Clear success metrics
- ✅ **Scalable** - Foundation for Worlds 2-6
- ✅ **Player-Centric** - Flow state over frustration

**Next Step:** Begin Phase 1 (Create 1-1, 1-2, 1-3 + Fix 1-15)

---

**Revised by:** Claude Sonnet 4.5 (with Plan Agent)
**For:** Mariam Jongle (Unity 6 Mobile Rhythm/Arcade Game)
**Theme:** Ivorian Culture + Coupé-Décalé Music

🎵 *"Chaque niveau est une chanson. Chaque combo est une phrase. Tu ne joues pas un jeu — tu joues un instrument."* 🎵
