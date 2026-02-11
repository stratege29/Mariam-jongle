using UnityEditor;
using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Editor
{
    public static class ProgressMenu
    {
        [MenuItem("Mariam Jongle/Reset Player Progress")]
        public static void ResetProgress()
        {
            if (EditorUtility.DisplayDialog(
                "Reset Player Progress",
                "Are you sure you want to reset ALL player progress?\n\n" +
                "This will delete:\n" +
                "- All level stars\n" +
                "- Cauris balance\n" +
                "- Lives\n" +
                "- High scores\n" +
                "- Equipment unlocks\n\n" +
                "This action cannot be undone.",
                "Reset Progress",
                "Cancel"))
            {
                PlayerProgress.ResetAll();
                Debug.Log("<color=green>[Mariam Jongle]</color> Player progress has been reset.");
                EditorUtility.DisplayDialog(
                    "Success",
                    "Player progress has been reset.\n\nYou will start from Level 1-1 when you play the game.",
                    "OK");
            }
        }

        [MenuItem("Mariam Jongle/Add 1000 Cauris")]
        public static void AddCauris()
        {
            PlayerProgress.AddCauris(1000);
            int total = PlayerProgress.GetCauris();
            Debug.Log($"<color=green>[Mariam Jongle]</color> Added 1000 cauris. Total: {total}");
            EditorUtility.DisplayDialog("Success", $"Added 1000 cauris.\n\nTotal cauris: {total}", "OK");
        }

        [MenuItem("Mariam Jongle/Refill Lives")]
        public static void RefillLives()
        {
            PlayerProgress.RefillLives();
            int lives = PlayerProgress.GetLives();
            Debug.Log($"<color=green>[Mariam Jongle]</color> Lives refilled to {lives}");
            EditorUtility.DisplayDialog("Success", $"Lives refilled to {lives}", "OK");
        }

        [MenuItem("Mariam Jongle/Unlock All Levels (World 1)")]
        public static void UnlockAllLevels()
        {
            for (int i = 1; i <= 16; i++)
            {
                PlayerProgress.SetLevelStars($"1-{i}", 3);
            }
            Debug.Log("<color=green>[Mariam Jongle]</color> All World 1 levels unlocked with 3 stars.");
            EditorUtility.DisplayDialog("Success", "All World 1 levels unlocked with 3 stars!", "OK");
        }

        [MenuItem("Mariam Jongle/Show Player Stats")]
        public static void ShowStats()
        {
            int cauris = PlayerProgress.GetCauris();
            int lives = PlayerProgress.GetLives();
            int highScore = PlayerProgress.GetHighScore();
            int totalStars = PlayerProgress.GetTotalStars();
            int worldStars = PlayerProgress.GetWorldStars(1);
            int totalGames = PlayerProgress.GetTotalGames();
            bool noAds = PlayerProgress.HasNoAds();

            string stats = $"=== PLAYER STATS ===\n\n" +
                          $"Cauris: {cauris}\n" +
                          $"Lives: {lives}/5\n" +
                          $"High Score: {highScore}\n" +
                          $"Total Stars: {totalStars}\n" +
                          $"World 1 Stars: {worldStars}/48\n" +
                          $"Total Games: {totalGames}\n" +
                          $"No Ads Purchased: {(noAds ? "Yes" : "No")}";

            Debug.Log($"<color=cyan>[Mariam Jongle]</color>\n{stats}");
            EditorUtility.DisplayDialog("Player Stats", stats, "OK");
        }
    }
}
