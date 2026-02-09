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
