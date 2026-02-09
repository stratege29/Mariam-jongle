using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace MariamJongle.Data
{
    /// <summary>
    /// Central database of all levels. Provides query methods for
    /// level lookup, world progression, and unlock checks.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "MariamJongle/Database/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        [Header("All Levels")]
        public List<LevelData> allLevels = new List<LevelData>();

        [Header("World Unlock Stars")]
        [Tooltip("Stars required to unlock each world (index 0 = world 1)")]
        public int[] worldUnlockStars = new int[] { 0, 20, 50, 90, 140, 200 };

        public LevelData GetLevelById(string levelId)
        {
            return allLevels.FirstOrDefault(l => l.levelId == levelId);
        }

        public List<LevelData> GetLevelsForWorld(int worldIndex)
        {
            return allLevels
                .Where(l => l.worldIndex == worldIndex)
                .OrderBy(l => l.levelIndex)
                .ToList();
        }

        public LevelData GetFirstLevelOfWorld(int worldIndex)
        {
            return allLevels
                .Where(l => l.worldIndex == worldIndex)
                .OrderBy(l => l.levelIndex)
                .FirstOrDefault();
        }

        public LevelData GetNextLevel(LevelData currentLevel)
        {
            // Try next level in same world
            LevelData next = allLevels.FirstOrDefault(l =>
                l.worldIndex == currentLevel.worldIndex &&
                l.levelIndex == currentLevel.levelIndex + 1);

            if (next != null) return next;

            // Otherwise, first level of next world
            return GetFirstLevelOfWorld(currentLevel.worldIndex + 1);
        }

        public bool IsWorldUnlocked(int worldIndex, int totalStars)
        {
            if (worldIndex < 1 || worldIndex > worldUnlockStars.Length) return false;
            return totalStars >= worldUnlockStars[worldIndex - 1];
        }

        public int GetMaxStarsForWorld(int worldIndex)
        {
            return GetLevelsForWorld(worldIndex).Count * 3;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-populate from folder")]
        private void AutoPopulate()
        {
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

            allLevels = allLevels.OrderBy(l => l.worldIndex).ThenBy(l => l.levelIndex).ToList();
            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"Found {allLevels.Count} levels");
        }
#endif
    }
}
