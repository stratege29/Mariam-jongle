#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using MariamJongle.Data;

namespace MariamJongle.Editor
{
    /// <summary>
    /// One-click creation of all Level 1-5 ScriptableObject assets.
    /// Access via MariamJongle > Create > Create All Level 1-5 Assets.
    /// </summary>
    public static class LevelCreationHelper
    {
        private const string BASE_PATH = "Assets/_Project/ScriptableObjects";

        [MenuItem("Mariam Jongle/Create/Create All Level 1-5 Assets")]
        public static void CreateAllAssets()
        {
            CreateFolders();
            CreatePatterns();
            CreateEnvironment();
            CreateCharacter();
            CreateShoes();
            CreateBalls();
            CreateObjectives();
            CreateLevels();
            CreateDatabase();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("=== All Level 1-5 assets created! ===");
        }

        private static void CreateFolders()
        {
            EnsureFolder($"{BASE_PATH}/Levels/World1");
            EnsureFolder($"{BASE_PATH}/Objectives");
            EnsureFolder($"{BASE_PATH}/Patterns");
            EnsureFolder($"{BASE_PATH}/Characters");
            EnsureFolder($"{BASE_PATH}/Equipment/Shoes");
            EnsureFolder($"{BASE_PATH}/Equipment/Balls");
            EnsureFolder($"{BASE_PATH}/Environments");
        }

        private static void CreatePatterns()
        {
            var random = ScriptableObject.CreateInstance<StarPatternData>();
            random.patternId = "PATTERN_RANDOM";
            random.displayName = "Random";
            random.patternType = PatternType.Random;
            random.baseInterval = 3f;
            random.intervalVariation = 0.5f;
            random.starDuration = 4f;
            CreateAsset(random, $"{BASE_PATH}/Patterns/Pattern_Random.asset");

            var sequence = ScriptableObject.CreateInstance<StarPatternData>();
            sequence.patternId = "PATTERN_SEQUENCE";
            sequence.displayName = "Sequence";
            sequence.patternType = PatternType.Sequence;
            sequence.baseInterval = 3f;
            sequence.intervalVariation = 0f;
            sequence.sequence = new MemberType[] { MemberType.Pied, MemberType.Tete, MemberType.Epaule };
            sequence.starDuration = 4f;
            CreateAsset(sequence, $"{BASE_PATH}/Patterns/Pattern_Sequence.asset");

            Debug.Log("  Patterns created.");
        }

        private static void CreateEnvironment()
        {
            var env = ScriptableObject.CreateInstance<EnvironmentData>();
            env.environmentId = "ENV_ABIDJAN";
            env.displayName = "Abidjan";
            env.cityName = "Abidjan";
            env.worldIndex = 1;
            env.ambientColor = Color.white;
            env.skyColor = new Color(0.5f, 0.85f, 1f);
            env.lightIntensity = 1.2f;
            env.lightColor = new Color(1f, 0.95f, 0.8f);
            env.difficultyModifier = 1.0f;
            env.hasWind = false;
            env.hasRain = false;
            env.hasTide = false;
            CreateAsset(env, $"{BASE_PATH}/Environments/Environment_Abidjan.asset");

            Debug.Log("  Environment created.");
        }

        private static void CreateCharacter()
        {
            var mariam = ScriptableObject.CreateInstance<CharacterData>();
            mariam.characterId = "CHAR_MARIAM";
            mariam.displayName = "Mariam";
            mariam.title = "La Griotte";
            mariam.description = "Équilibrée et polyvalente. Parfaite pour apprendre.";
            mariam.isUnlockedByDefault = true;
            mariam.unlockCost = 0;
            mariam.piedSpeedMod = 1.0f;
            mariam.teteSpeedMod = 1.0f;
            mariam.epauleSpeedMod = 1.0f;
            mariam.comboMultiplier = 1.1f;
            mariam.starFrequencyBonus = 0f;
            mariam.scoreBonus = 0f;
            CreateAsset(mariam, $"{BASE_PATH}/Characters/Character_Mariam.asset");

            Debug.Log("  Character created.");
        }

        private static void CreateShoes()
        {
            var tong = ScriptableObject.CreateInstance<ShoeData>();
            tong.shoeId = "SHOE_TONG_BASIC";
            tong.displayName = "Tong basique";
            tong.description = "La tong classique. Rien de spécial mais ça fait le job.";
            tong.rarity = Rarity.Common;
            tong.isUnlockedByDefault = true;
            tong.caurisCost = 0;
            tong.piedSpeedMod = 0f;
            tong.allBarsSpeedMod = 0f;
            tong.perfectZoneMod = 0f;
            tong.scoreMultiplier = 1.0f;
            CreateAsset(tong, $"{BASE_PATH}/Equipment/Shoes/Shoe_Tong_Basic.asset");

            var leke = ScriptableObject.CreateInstance<ShoeData>();
            leke.shoeId = "SHOE_LEKE_BASIC";
            leke.displayName = "Lèkè classique";
            leke.description = "Chaussures de quartier confortables. Ralentit légèrement toutes les barres.";
            leke.rarity = Rarity.Common;
            leke.isUnlockedByDefault = false;
            leke.caurisCost = 100;
            leke.piedSpeedMod = -0.1f;
            leke.allBarsSpeedMod = -0.05f;
            leke.perfectZoneMod = 0f;
            leke.scoreMultiplier = 1.0f;
            CreateAsset(leke, $"{BASE_PATH}/Equipment/Shoes/Shoe_Leke_Basic.asset");

            Debug.Log("  Shoes created.");
        }

        private static void CreateBalls()
        {
            var cloth = ScriptableObject.CreateInstance<BallData>();
            cloth.ballId = "BALL_CLOTH";
            cloth.displayName = "Balle chiffon";
            cloth.description = "Balle en tissu légère. Tombe doucement et ralentit les barres.";
            cloth.rarity = Rarity.Common;
            cloth.isUnlockedByDefault = true;
            cloth.caurisCost = 0;
            cloth.gravityMultiplier = 0.5f;
            cloth.bounceMultiplier = 0.8f;
            cloth.sizeMultiplier = 1.2f;
            cloth.barsSpeedMod = -0.2f;
            cloth.scoreMultiplier = 1.0f;
            cloth.glowColor = new Color(0.8f, 0.6f, 0.3f);
            CreateAsset(cloth, $"{BASE_PATH}/Equipment/Balls/Ball_Cloth.asset");

            var orange = ScriptableObject.CreateInstance<BallData>();
            orange.ballId = "BALL_ORANGE";
            orange.displayName = "Orange";
            orange.description = "Une orange ! Gravité moyenne et bonus sur les parfaits.";
            orange.rarity = Rarity.Common;
            orange.isUnlockedByDefault = true;
            orange.caurisCost = 0;
            orange.gravityMultiplier = 0.8f;
            orange.bounceMultiplier = 1.0f;
            orange.sizeMultiplier = 1.0f;
            orange.barsSpeedMod = 0f;
            orange.scoreMultiplier = 1.0f;
            orange.glowColor = new Color(1f, 0.6f, 0f);
            CreateAsset(orange, $"{BASE_PATH}/Equipment/Balls/Ball_Orange.asset");

            Debug.Log("  Balls created.");
        }

        private static void CreateObjectives()
        {
            // 1-1: Score 1000
            var obj1 = ScriptableObject.CreateInstance<ScoreObjective>();
            obj1.objectiveId = "OBJ_1_1";
            obj1.displayName = "Score 1000";
            obj1.description = "Atteins 1000 points";
            obj1.targetScore = 1000;
            obj1.star1Threshold = 1000;
            obj1.star2Threshold = 1500;
            obj1.star3Threshold = 2000;
            CreateAsset(obj1, $"{BASE_PATH}/Objectives/Obj_1_1_Score1000.asset");

            // 1-2: Score 1500
            var obj2 = ScriptableObject.CreateInstance<ScoreObjective>();
            obj2.objectiveId = "OBJ_1_2";
            obj2.displayName = "Score 1500";
            obj2.description = "Atteins 1500 points";
            obj2.targetScore = 1500;
            obj2.star1Threshold = 1500;
            obj2.star2Threshold = 2000;
            obj2.star3Threshold = 3000;
            CreateAsset(obj2, $"{BASE_PATH}/Objectives/Obj_1_2_Score1500.asset");

            // 1-3: Survival 45s
            var obj3 = ScriptableObject.CreateInstance<SurvivalObjective>();
            obj3.objectiveId = "OBJ_1_3";
            obj3.displayName = "Survie 45s";
            obj3.description = "Tiens 45 secondes";
            obj3.targetTime = 45f;
            obj3.star1Threshold = 45;
            obj3.star2Threshold = 60;
            obj3.star3Threshold = 75;
            CreateAsset(obj3, $"{BASE_PATH}/Objectives/Obj_1_3_Survival45.asset");

            // 1-4: Score 1200
            var obj4 = ScriptableObject.CreateInstance<ScoreObjective>();
            obj4.objectiveId = "OBJ_1_4";
            obj4.displayName = "Score 1200";
            obj4.description = "Atteins 1200 points";
            obj4.targetScore = 1200;
            obj4.star1Threshold = 1200;
            obj4.star2Threshold = 1800;
            obj4.star3Threshold = 2500;
            CreateAsset(obj4, $"{BASE_PATH}/Objectives/Obj_1_4_Score1200.asset");

            // 1-5: Combo 10 stars
            var obj5 = ScriptableObject.CreateInstance<ComboObjective>();
            obj5.objectiveId = "OBJ_1_5";
            obj5.displayName = "10 étoiles";
            obj5.description = "Collecte 10 étoiles";
            obj5.targetStars = 10;
            obj5.star1Threshold = 10;
            obj5.star2Threshold = 15;
            obj5.star3Threshold = 20;
            CreateAsset(obj5, $"{BASE_PATH}/Objectives/Obj_1_5_Combo10.asset");

            Debug.Log("  Objectives created.");
        }

        private static void CreateLevels()
        {
            var patternRandom = AssetDatabase.LoadAssetAtPath<StarPatternData>($"{BASE_PATH}/Patterns/Pattern_Random.asset");
            var patternSequence = AssetDatabase.LoadAssetAtPath<StarPatternData>($"{BASE_PATH}/Patterns/Pattern_Sequence.asset");
            var envAbidjan = AssetDatabase.LoadAssetAtPath<EnvironmentData>($"{BASE_PATH}/Environments/Environment_Abidjan.asset");

            // Level 1-1: Plateau
            var l1 = ScriptableObject.CreateInstance<LevelData>();
            l1.levelId = "1-1";
            l1.levelName = "Plateau";
            l1.locationName = "Quartier Plateau";
            l1.description = "Bienvenue à Abidjan ! Apprends les bases du jonglage.";
            l1.worldIndex = 1;
            l1.levelIndex = 1;
            l1.levelType = LevelType.Score;
            l1.targetScore = 1000;
            l1.star1Threshold = 1000;
            l1.star2Threshold = 1500;
            l1.star3Threshold = 2000;
            l1.objective = AssetDatabase.LoadAssetAtPath<LevelObjective>($"{BASE_PATH}/Objectives/Obj_1_1_Score1000.asset");
            l1.baseSpeedMultiplier = 0.8f;
            l1.speedType = SpeedType.Constant;
            l1.starPattern = patternRandom;
            l1.starSpawnInterval = 4.0f;
            l1.piedEnabled = true;
            l1.teteEnabled = true;
            l1.epauleEnabled = true;
            l1.environment = envAbidjan;
            l1.baseCaurisReward = 20;
            l1.caurisPerStar = 10;
            CreateAsset(l1, $"{BASE_PATH}/Levels/World1/Level_1_1_Plateau.asset");

            // Level 1-2: Adjamé
            var l2 = ScriptableObject.CreateInstance<LevelData>();
            l2.levelId = "1-2";
            l2.levelName = "Adjamé";
            l2.locationName = "Marché d'Adjamé";
            l2.description = "Le marché s'anime ! La vitesse augmente légèrement.";
            l2.worldIndex = 1;
            l2.levelIndex = 2;
            l2.levelType = LevelType.Score;
            l2.targetScore = 1500;
            l2.star1Threshold = 1500;
            l2.star2Threshold = 2000;
            l2.star3Threshold = 3000;
            l2.objective = AssetDatabase.LoadAssetAtPath<LevelObjective>($"{BASE_PATH}/Objectives/Obj_1_2_Score1500.asset");
            l2.baseSpeedMultiplier = 0.9f;
            l2.speedType = SpeedType.Constant;
            l2.starPattern = patternRandom;
            l2.starSpawnInterval = 3.5f;
            l2.piedEnabled = true;
            l2.teteEnabled = true;
            l2.epauleEnabled = true;
            l2.environment = envAbidjan;
            l2.baseCaurisReward = 25;
            l2.caurisPerStar = 10;
            CreateAsset(l2, $"{BASE_PATH}/Levels/World1/Level_1_2_Adjame.asset");

            // Level 1-3: Treichville
            var l3 = ScriptableObject.CreateInstance<LevelData>();
            l3.levelId = "1-3";
            l3.levelName = "Treichville";
            l3.locationName = "Quartier Treichville";
            l3.description = "Tiens bon dans le quartier ! Premier objectif de survie.";
            l3.worldIndex = 1;
            l3.levelIndex = 3;
            l3.levelType = LevelType.Survival;
            l3.targetTime = 45f;
            l3.star1Threshold = 45;
            l3.star2Threshold = 60;
            l3.star3Threshold = 75;
            l3.objective = AssetDatabase.LoadAssetAtPath<LevelObjective>($"{BASE_PATH}/Objectives/Obj_1_3_Survival45.asset");
            l3.baseSpeedMultiplier = 1.0f;
            l3.speedType = SpeedType.Constant;
            l3.starPattern = patternRandom;
            l3.starSpawnInterval = 3.0f;
            l3.piedEnabled = true;
            l3.teteEnabled = true;
            l3.epauleEnabled = true;
            l3.environment = envAbidjan;
            l3.baseCaurisReward = 30;
            l3.caurisPerStar = 10;
            CreateAsset(l3, $"{BASE_PATH}/Levels/World1/Level_1_3_Treichville.asset");

            // Level 1-4: Marcory (repos)
            var l4 = ScriptableObject.CreateInstance<LevelData>();
            l4.levelId = "1-4";
            l4.levelName = "Marcory";
            l4.locationName = "Zone 4, Marcory";
            l4.description = "Respire un peu... Niveau de repos avec pattern séquence.";
            l4.worldIndex = 1;
            l4.levelIndex = 4;
            l4.levelType = LevelType.Score;
            l4.targetScore = 1200;
            l4.star1Threshold = 1200;
            l4.star2Threshold = 1800;
            l4.star3Threshold = 2500;
            l4.objective = AssetDatabase.LoadAssetAtPath<LevelObjective>($"{BASE_PATH}/Objectives/Obj_1_4_Score1200.asset");
            l4.baseSpeedMultiplier = 0.85f;
            l4.speedType = SpeedType.Constant;
            l4.starPattern = patternSequence;
            l4.starSpawnInterval = 3.5f;
            l4.piedEnabled = true;
            l4.teteEnabled = true;
            l4.epauleEnabled = true;
            l4.environment = envAbidjan;
            l4.baseCaurisReward = 25;
            l4.caurisPerStar = 10;
            CreateAsset(l4, $"{BASE_PATH}/Levels/World1/Level_1_4_Marcory.asset");

            // Level 1-5: Cocody
            var l5 = ScriptableObject.CreateInstance<LevelData>();
            l5.levelId = "1-5";
            l5.levelName = "Cocody";
            l5.locationName = "Quartier Cocody";
            l5.description = "Attrape les étoiles pour des combos ! Introduction au système de combo.";
            l5.worldIndex = 1;
            l5.levelIndex = 5;
            l5.levelType = LevelType.Combo;
            l5.targetStars = 10;
            l5.star1Threshold = 10;
            l5.star2Threshold = 15;
            l5.star3Threshold = 20;
            l5.objective = AssetDatabase.LoadAssetAtPath<LevelObjective>($"{BASE_PATH}/Objectives/Obj_1_5_Combo10.asset");
            l5.baseSpeedMultiplier = 1.0f;
            l5.speedType = SpeedType.Constant;
            l5.starPattern = patternSequence;
            l5.starSpawnInterval = 2.5f;
            l5.piedEnabled = true;
            l5.teteEnabled = true;
            l5.epauleEnabled = true;
            l5.environment = envAbidjan;
            l5.baseCaurisReward = 35;
            l5.caurisPerStar = 15;
            CreateAsset(l5, $"{BASE_PATH}/Levels/World1/Level_1_5_Cocody.asset");

            Debug.Log("  Levels 1-5 created.");
        }

        private static void CreateDatabase()
        {
            var db = ScriptableObject.CreateInstance<LevelDatabase>();
            db.worldUnlockStars = new int[] { 0, 20, 50, 90, 140, 200 };

            string[] names = { "Plateau", "Adjame", "Treichville", "Marcory", "Cocody" };
            for (int i = 0; i < names.Length; i++)
            {
                string path = $"{BASE_PATH}/Levels/World1/Level_1_{i + 1}_{names[i]}.asset";
                var level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null)
                    db.allLevels.Add(level);
                else
                    Debug.LogWarning($"Could not load: {path}");
            }

            CreateAsset(db, $"{BASE_PATH}/LevelDatabase.asset");
            Debug.Log($"  LevelDatabase created with {db.allLevels.Count} levels.");
        }

        /// <summary>
        /// Batch-update all World 1 levels with visual identity, forgiving mode,
        /// progressive mechanics, and time of day settings.
        /// </summary>
        [MenuItem("Mariam Jongle/Update/Apply Game Level Plan Fields")]
        public static void ApplyGameLevelPlanFields()
        {
            string levelPath = $"{BASE_PATH}/Levels/World1";

            // Per-level config: timeOfDay, barTintColor, accentColor, buttonBaseColor,
            // forgiving, forgivingRefill%, forgivingCooldown, forgivingScorePenalty,
            // fatigueEnabled, djembeEnabled, comboTimeoutOverride, starDurationMultiplier
            var configs = new[]
            {
                // 1-1 Plateau (Tutorial)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Morning,
                    barTint = c(0.35f, 0.85f, 0.45f), accent = c(0.5f, 1f, 0.6f), buttonBase = c(0.12f, 0.18f, 0.12f),
                    forgiving = true, refillPct = 40f, cooldown = 0.8f, penalty = 30,
                    fatigue = false, djembe = false, comboTimeout = 10f, starDuration = 1.5f
                },
                // 1-2 Adjame (Tutorial)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Morning,
                    barTint = c(0.35f, 0.85f, 0.45f), accent = c(0.5f, 1f, 0.6f), buttonBase = c(0.12f, 0.18f, 0.12f),
                    forgiving = true, refillPct = 35f, cooldown = 1.0f, penalty = 40,
                    fatigue = false, djembe = false, comboTimeout = 10f, starDuration = 1.5f
                },
                // 1-3 Treichville (Tutorial)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Morning,
                    barTint = c(0.35f, 0.85f, 0.45f), accent = c(0.5f, 1f, 0.6f), buttonBase = c(0.12f, 0.18f, 0.12f),
                    forgiving = true, refillPct = 30f, cooldown = 1.2f, penalty = 50,
                    fatigue = false, djembe = true, comboTimeout = 8f, starDuration = 1.3f
                },
                // 1-4 Marcory (Apprentissage)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Morning,
                    barTint = c(0.30f, 0.70f, 0.95f), accent = c(0.4f, 0.85f, 1f), buttonBase = c(0.1f, 0.15f, 0.2f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 7f, starDuration = 1.2f
                },
                // 1-5 Cocody (Apprentissage)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Afternoon,
                    barTint = c(0.30f, 0.70f, 0.95f), accent = c(0.4f, 0.85f, 1f), buttonBase = c(0.1f, 0.15f, 0.2f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 6f, starDuration = 1.1f
                },
                // 1-6 Yopougon (Apprentissage)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Afternoon,
                    barTint = c(0.30f, 0.70f, 0.95f), accent = c(0.4f, 0.85f, 1f), buttonBase = c(0.1f, 0.15f, 0.2f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 6f, starDuration = 1.0f
                },
                // 1-7 Abobo (Challenge)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Afternoon,
                    barTint = c(0.70f, 0.35f, 0.90f), accent = c(0.85f, 0.5f, 1f), buttonBase = c(0.18f, 0.1f, 0.22f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 5f, starDuration = 1.0f
                },
                // 1-8 Riviera (Challenge)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Afternoon,
                    barTint = c(0.70f, 0.35f, 0.90f), accent = c(0.85f, 0.5f, 1f), buttonBase = c(0.18f, 0.1f, 0.22f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 5f, starDuration = 1.0f
                },
                // 1-9 Koumassi (Challenge)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Sunset,
                    barTint = c(0.70f, 0.35f, 0.90f), accent = c(0.85f, 0.5f, 1f), buttonBase = c(0.18f, 0.1f, 0.22f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 5f, starDuration = 0.9f
                },
                // 1-10 Port-Bouet (Challenge)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Sunset,
                    barTint = c(0.70f, 0.35f, 0.90f), accent = c(0.85f, 0.5f, 1f), buttonBase = c(0.18f, 0.1f, 0.22f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 5f, starDuration = 0.9f
                },
                // 1-11 Bingerville (Expert)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Sunset,
                    barTint = c(0.95f, 0.65f, 0.20f), accent = c(1f, 0.8f, 0.3f), buttonBase = c(0.22f, 0.15f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 4.5f, starDuration = 0.85f
                },
                // 1-12 Grand-Bassam (Expert)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Sunset,
                    barTint = c(0.95f, 0.65f, 0.20f), accent = c(1f, 0.8f, 0.3f), buttonBase = c(0.22f, 0.15f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 4.5f, starDuration = 0.85f
                },
                // 1-13 Banco (Expert)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Night,
                    barTint = c(0.95f, 0.65f, 0.20f), accent = c(1f, 0.8f, 0.3f), buttonBase = c(0.22f, 0.15f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 4f, starDuration = 0.8f
                },
                // 1-14 Zone4 (Maitre)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Night,
                    barTint = c(0.95f, 0.25f, 0.20f), accent = c(1f, 0.85f, 0.15f), buttonBase = c(0.25f, 0.08f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 4f, starDuration = 0.8f
                },
                // 1-15 Plateau-Dokui (Maitre)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Night,
                    barTint = c(0.95f, 0.25f, 0.20f), accent = c(1f, 0.85f, 0.15f), buttonBase = c(0.25f, 0.08f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 3.5f, starDuration = 0.7f
                },
                // 1-16 Pont HKB (Boss)
                new LevelPlanConfig {
                    timeOfDay = TimeOfDay.Storm,
                    barTint = c(0.95f, 0.25f, 0.20f), accent = c(1f, 0.85f, 0.15f), buttonBase = c(0.25f, 0.08f, 0.08f),
                    forgiving = false, refillPct = 30f, cooldown = 1f, penalty = 50,
                    fatigue = true, djembe = true, comboTimeout = 3f, starDuration = 0.7f
                },
            };

            string[] guids = AssetDatabase.FindAssets("t:LevelData", new[] { levelPath });
            int updated = 0;

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var level = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
                if (level == null) continue;

                int idx = level.levelIndex - 1;
                if (idx < 0 || idx >= configs.Length) continue;

                var cfg = configs[idx];

                // Visual Identity
                level.barTintColor = cfg.barTint;
                level.accentColor = cfg.accent;
                level.buttonBaseColor = cfg.buttonBase;

                // Time of Day
                level.timeOfDay = cfg.timeOfDay;

                // Forgiving Mode
                level.forgivingMode = cfg.forgiving;
                level.forgivingRefillPercent = cfg.refillPct;
                level.forgivingCooldown = cfg.cooldown;
                level.forgivingScorePenalty = cfg.penalty;

                // Progressive Mechanics
                level.fatigueEnabled = cfg.fatigue;
                level.djembeEnabled = cfg.djembe;
                level.comboTimeoutOverride = cfg.comboTimeout;
                level.starDurationMultiplier = cfg.starDuration;

                EditorUtility.SetDirty(level);
                updated++;
                Debug.Log($"  Updated {level.levelId} {level.levelName}");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"=== Applied Game Level Plan fields to {updated} levels ===");
        }

        private static Color c(float r, float g, float b) => new Color(r, g, b, 1f);

        private struct LevelPlanConfig
        {
            public TimeOfDay timeOfDay;
            public Color barTint, accent, buttonBase;
            public bool forgiving;
            public float refillPct, cooldown;
            public int penalty;
            public bool fatigue, djembe;
            public float comboTimeout, starDuration;
        }

        // =================================================================
        // DJEMBE BONUS SETUP
        // =================================================================

        [MenuItem("Mariam Jongle/Create/Create Djembe Bonus Assets")]
        public static void CreateDjembeBonusAssets()
        {
            string bonusPath = $"{BASE_PATH}/DjembeBonuses";
            EnsureFolder(bonusPath);

            // --- Coupé: Freeze drain ---
            var coupe = ScriptableObject.CreateInstance<DjembeBonusType>();
            coupe.bonusId = "coupe";
            coupe.displayName = "Coupé!";
            coupe.description = "Freeze les barres pendant quelques secondes.";
            coupe.minGrooveTier = 0;
            coupe.activationBeats = 3;
            coupe.spawnWeight = 6;
            coupe.effectType = BonusEffectType.FreezeDrain;
            coupe.duration = 4f;
            coupe.strength = 1f;
            coupe.goodTimingMultiplier = 0.7f;
            coupe.effectColor = new Color(0.3f, 0.7f, 1f);
            coupe.missedPenalty = 5f;
            CreateAsset(coupe, $"{bonusPath}/DjembeBonus_Coupe.asset");

            // --- Magie: Refill lowest bar ---
            var magie = ScriptableObject.CreateInstance<DjembeBonusType>();
            magie.bonusId = "magie";
            magie.displayName = "Magie!";
            magie.description = "Recharge la barre la plus basse instantanément.";
            magie.minGrooveTier = 0;
            magie.activationBeats = 2;
            magie.spawnWeight = 7;
            magie.effectType = BonusEffectType.RefillLowest;
            magie.duration = 0f; // instant
            magie.strength = 1f;
            magie.goodTimingMultiplier = 0.7f;
            magie.effectColor = new Color(0.2f, 1f, 0.6f);
            magie.missedPenalty = 5f;
            CreateAsset(magie, $"{bonusPath}/DjembeBonus_Magie.asset");

            // --- Décalé: Slow tempo ---
            var decale = ScriptableObject.CreateInstance<DjembeBonusType>();
            decale.bonusId = "decale";
            decale.displayName = "Décalé!";
            decale.description = "Ralentit le tempo pendant quelques secondes.";
            decale.minGrooveTier = 1;
            decale.activationBeats = 3;
            decale.spawnWeight = 5;
            decale.effectType = BonusEffectType.SlowTempo;
            decale.duration = 5f;
            decale.strength = 0.6f; // 60% speed
            decale.goodTimingMultiplier = 0.7f;
            decale.effectColor = new Color(0.6f, 0.3f, 0.9f);
            decale.missedPenalty = 5f;
            CreateAsset(decale, $"{bonusPath}/DjembeBonus_Decale.asset");

            // --- Atalaku: Double score ---
            var atalaku = ScriptableObject.CreateInstance<DjembeBonusType>();
            atalaku.bonusId = "atalaku";
            atalaku.displayName = "Atalaku!";
            atalaku.description = "Double les points pendant quelques secondes.";
            atalaku.minGrooveTier = 1;
            atalaku.activationBeats = 4;
            atalaku.spawnWeight = 5;
            atalaku.effectType = BonusEffectType.DoubleScore;
            atalaku.duration = 5f;
            atalaku.strength = 2f; // 2x score
            atalaku.goodTimingMultiplier = 0.7f;
            atalaku.effectColor = new Color(1f, 0.84f, 0f);
            atalaku.missedPenalty = 5f;
            CreateAsset(atalaku, $"{bonusPath}/DjembeBonus_Atalaku.asset");

            // --- Griot: Star boost ---
            var griot = ScriptableObject.CreateInstance<DjembeBonusType>();
            griot.bonusId = "griot";
            griot.displayName = "Griot!";
            griot.description = "Les étoiles apparaissent 2x plus vite.";
            griot.minGrooveTier = 2;
            griot.activationBeats = 4;
            griot.spawnWeight = 4;
            griot.effectType = BonusEffectType.StarBoost;
            griot.duration = 5f;
            griot.strength = 2f; // 2x spawn rate
            griot.goodTimingMultiplier = 0.7f;
            griot.effectColor = new Color(1f, 0.5f, 0.2f);
            griot.missedPenalty = 8f;
            CreateAsset(griot, $"{bonusPath}/DjembeBonus_Griot.asset");

            // --- Bouclier: Shield ---
            var bouclier = ScriptableObject.CreateInstance<DjembeBonusType>();
            bouclier.bonusId = "bouclier";
            bouclier.displayName = "Bouclier!";
            bouclier.description = "Empêche le prochain game-over.";
            bouclier.minGrooveTier = 3;
            bouclier.activationBeats = 4;
            bouclier.spawnWeight = 2;
            bouclier.effectType = BonusEffectType.Shield;
            bouclier.duration = 0f; // passive until consumed
            bouclier.strength = 1f;
            bouclier.goodTimingMultiplier = 0.7f;
            bouclier.effectColor = new Color(1f, 1f, 0.4f);
            bouclier.missedPenalty = 10f;
            CreateAsset(bouclier, $"{bonusPath}/DjembeBonus_Bouclier.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("=== 6 Djembe Bonus assets created! ===");
        }

        [MenuItem("Mariam Jongle/Apply/Assign Djembe Bonuses to W1 Levels")]
        public static void AssignDjembeBonusesToLevels()
        {
            string bonusPath = $"{BASE_PATH}/DjembeBonuses";
            string levelPath = $"{BASE_PATH}/Levels/World1";

            // Load bonus assets
            var coupe = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Coupe.asset");
            var magie = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Magie.asset");
            var decale = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Decale.asset");
            var atalaku = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Atalaku.asset");
            var griot = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Griot.asset");
            var bouclier = AssetDatabase.LoadAssetAtPath<DjembeBonusType>($"{bonusPath}/DjembeBonus_Bouclier.asset");

            if (coupe == null || magie == null || decale == null ||
                atalaku == null || griot == null || bouclier == null)
            {
                Debug.LogError("[LevelCreationHelper] Missing bonus assets! Run 'Create Djembe Bonus Assets' first.");
                return;
            }

            // Progression: which bonuses are available per level range
            // 1-3: Coupe + Magie
            // 4-7: + Decale
            // 8-11: + Atalaku
            // 12-14: + Griot
            // 15-16: All 6 (+ Bouclier)
            DjembeBonusType[][] bonusByLevel = new DjembeBonusType[16][];
            var tier1 = new[] { coupe, magie };
            var tier2 = new[] { coupe, magie, decale };
            var tier3 = new[] { coupe, magie, decale, atalaku };
            var tier4 = new[] { coupe, magie, decale, atalaku, griot };
            var tier5 = new[] { coupe, magie, decale, atalaku, griot, bouclier };

            // Level indices 0-2 (1-1 to 1-3)
            bonusByLevel[0] = tier1;
            bonusByLevel[1] = tier1;
            bonusByLevel[2] = tier1;
            // Level indices 3-6 (1-4 to 1-7)
            bonusByLevel[3] = tier2;
            bonusByLevel[4] = tier2;
            bonusByLevel[5] = tier2;
            bonusByLevel[6] = tier2;
            // Level indices 7-10 (1-8 to 1-11)
            bonusByLevel[7] = tier3;
            bonusByLevel[8] = tier3;
            bonusByLevel[9] = tier3;
            bonusByLevel[10] = tier3;
            // Level indices 11-13 (1-12 to 1-14)
            bonusByLevel[11] = tier4;
            bonusByLevel[12] = tier4;
            bonusByLevel[13] = tier4;
            // Level indices 14-15 (1-15 to 1-16)
            bonusByLevel[14] = tier5;
            bonusByLevel[15] = tier5;

            string[] guids = AssetDatabase.FindAssets("t:LevelData", new[] { levelPath });
            int updated = 0;

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var level = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
                if (level == null) continue;

                int idx = level.levelIndex - 1;
                if (idx < 0 || idx >= 16) continue;

                level.availableBonuses = bonusByLevel[idx];

                // Bonus spawn interval: faster for later levels
                // Early levels: 18s, Mid: 15s, Late: 12s, Boss: 10s
                if (idx <= 2) level.bonusSpawnInterval = 18f;
                else if (idx <= 6) level.bonusSpawnInterval = 16f;
                else if (idx <= 10) level.bonusSpawnInterval = 14f;
                else if (idx <= 13) level.bonusSpawnInterval = 12f;
                else level.bonusSpawnInterval = 10f;

                EditorUtility.SetDirty(level);
                updated++;
                Debug.Log($"  Assigned {bonusByLevel[idx].Length} bonuses to {level.levelId} {level.levelName} (interval: {level.bonusSpawnInterval}s)");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"=== Assigned djembe bonuses to {updated} W1 levels ===");
        }

        private static void CreateAsset(Object obj, string path)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
            {
                Debug.LogWarning($"Asset already exists: {path} (skipping)");
                return;
            }
            AssetDatabase.CreateAsset(obj, path);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            string[] parts = path.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }
    }
}
#endif
