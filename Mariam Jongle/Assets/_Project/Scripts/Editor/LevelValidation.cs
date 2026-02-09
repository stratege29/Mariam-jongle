#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using MariamJongle.Data;

namespace MariamJongle.Editor
{
    /// <summary>
    /// Editor menu tools for validating level data integrity.
    /// Access via MariamJongle > Validation menu.
    /// </summary>
    public static class LevelValidation
    {
        [MenuItem("Mariam Jongle/Validation/Validate All Levels")]
        public static void ValidateAllLevels()
        {
            string[] guids = AssetDatabase.FindAssets("t:LevelData");
            int errors = 0;
            int warnings = 0;

            Debug.Log($"--- Validating {guids.Length} levels ---");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level == null) continue;

                if (string.IsNullOrEmpty(level.levelId))
                {
                    Debug.LogError($"[{level.name}] Missing levelId!", level);
                    errors++;
                }

                if (string.IsNullOrEmpty(level.levelName))
                {
                    Debug.LogError($"[{level.levelId}] Missing levelName!", level);
                    errors++;
                }

                if (level.objective == null)
                {
                    Debug.LogError($"[{level.levelId}] No objective assigned!", level);
                    errors++;
                }
                else
                {
                    if (level.objective.star2Threshold < level.objective.star1Threshold)
                    {
                        Debug.LogError($"[{level.levelId}] star2 ({level.objective.star2Threshold}) < star1 ({level.objective.star1Threshold})!", level);
                        errors++;
                    }
                    if (level.objective.star3Threshold < level.objective.star2Threshold)
                    {
                        Debug.LogError($"[{level.levelId}] star3 ({level.objective.star3Threshold}) < star2 ({level.objective.star2Threshold})!", level);
                        errors++;
                    }
                }

                if (level.starPattern == null)
                {
                    Debug.LogWarning($"[{level.levelId}] No star pattern (will use default).", level);
                    warnings++;
                }

                if (level.environment == null)
                {
                    Debug.LogWarning($"[{level.levelId}] No environment assigned.", level);
                    warnings++;
                }

                if (level.worldIndex < 1 || level.worldIndex > 6)
                {
                    Debug.LogError($"[{level.levelId}] Invalid worldIndex: {level.worldIndex}", level);
                    errors++;
                }
                if (level.levelIndex < 1 || level.levelIndex > 16)
                {
                    Debug.LogError($"[{level.levelId}] Invalid levelIndex: {level.levelIndex}", level);
                    errors++;
                }

                if (level.baseSpeedMultiplier <= 0f)
                {
                    Debug.LogError($"[{level.levelId}] baseSpeedMultiplier <= 0!", level);
                    errors++;
                }

                float diff = level.CalculateDifficulty();
                Debug.Log($"  [{level.levelId}] {level.levelName} - Difficulty: {diff:F2}, Speed: {level.baseSpeedMultiplier}x");
            }

            Debug.Log($"--- Validation complete: {errors} errors, {warnings} warnings ---");
            if (errors == 0) Debug.Log("All levels validated successfully!");
        }

        [MenuItem("Mariam Jongle/Validation/Validate Characters")]
        public static void ValidateCharacters()
        {
            string[] guids = AssetDatabase.FindAssets("t:CharacterData");
            int errors = 0;

            Debug.Log($"--- Validating {guids.Length} characters ---");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                CharacterData character = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (character == null) continue;

                if (string.IsNullOrEmpty(character.characterId))
                {
                    Debug.LogError($"[{character.name}] Missing characterId!", character);
                    errors++;
                }

                Debug.Log($"  [{character.characterId}] {character.displayName} - Avg speed: {character.GetAverageSpeedMod():F2}");
            }
            Debug.Log($"--- Character validation: {errors} errors ---");
        }

        [MenuItem("Mariam Jongle/Validation/Validate Equipment")]
        public static void ValidateEquipment()
        {
            int errors = 0;

            string[] shoeGuids = AssetDatabase.FindAssets("t:ShoeData");
            Debug.Log($"--- Validating {shoeGuids.Length} shoes ---");
            foreach (string guid in shoeGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ShoeData shoe = AssetDatabase.LoadAssetAtPath<ShoeData>(path);
                if (shoe == null) continue;

                if (string.IsNullOrEmpty(shoe.shoeId))
                {
                    Debug.LogError($"[{shoe.name}] Missing shoeId!", shoe);
                    errors++;
                }
                Debug.Log($"  [{shoe.shoeId}] {shoe.displayName} - Pied: {shoe.piedSpeedMod:+0.0;-0.0}, All: {shoe.allBarsSpeedMod:+0.0;-0.0}");
            }

            string[] ballGuids = AssetDatabase.FindAssets("t:BallData");
            Debug.Log($"--- Validating {ballGuids.Length} balls ---");
            foreach (string guid in ballGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                BallData ball = AssetDatabase.LoadAssetAtPath<BallData>(path);
                if (ball == null) continue;

                if (string.IsNullOrEmpty(ball.ballId))
                {
                    Debug.LogError($"[{ball.name}] Missing ballId!", ball);
                    errors++;
                }
                Debug.Log($"  [{ball.ballId}] {ball.displayName} - Gravity: {ball.gravityMultiplier}x, Bounce: {ball.bounceMultiplier}x");
            }

            Debug.Log($"--- Equipment validation: {errors} errors ---");
        }

        [MenuItem("Mariam Jongle/Validation/Test Level 1-1 Simulation")]
        public static void TestLevel1_1Simulation()
        {
            LevelData level = FindLevel("1-1");
            if (level == null)
            {
                Debug.LogError("Level 1-1 not found! Run 'Create All Level 1-5 Assets' first.");
                return;
            }

            Debug.Log($"=== Testing Level: {level.levelId} - {level.levelName} ===");
            Debug.Log($"Speed: {level.baseSpeedMultiplier}x");
            Debug.Log($"Difficulty: {level.CalculateDifficulty():F2}");

            if (level.objective != null)
            {
                Debug.Log($"Objective: {level.objective.GetObjectiveText()}");

                GameplayState state = new GameplayState();

                state.currentScore = 500;
                Debug.Log($"Score 500: Done={level.objective.IsCompleted(state)}, Progress={level.objective.GetProgress(state):P0}, Stars={level.objective.CalculateStars(state)}");

                state.currentScore = 1000;
                Debug.Log($"Score 1000: Done={level.objective.IsCompleted(state)}, Progress={level.objective.GetProgress(state):P0}, Stars={level.objective.CalculateStars(state)}");

                state.currentScore = 1500;
                Debug.Log($"Score 1500: Done={level.objective.IsCompleted(state)}, Progress={level.objective.GetProgress(state):P0}, Stars={level.objective.CalculateStars(state)}");

                state.currentScore = 2000;
                Debug.Log($"Score 2000: Done={level.objective.IsCompleted(state)}, Progress={level.objective.GetProgress(state):P0}, Stars={level.objective.CalculateStars(state)}");
            }
            else
            {
                Debug.LogWarning("No objective assigned to level 1-1");
            }
        }

        [MenuItem("Mariam Jongle/Validation/Validate All")]
        public static void ValidateAll()
        {
            ValidateAllLevels();
            ValidateCharacters();
            ValidateEquipment();
        }

        private static LevelData FindLevel(string levelId)
        {
            string[] guids = AssetDatabase.FindAssets("t:LevelData");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null && level.levelId == levelId)
                    return level;
            }
            return null;
        }
    }
}
#endif
