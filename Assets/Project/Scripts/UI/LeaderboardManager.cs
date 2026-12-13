using System;
using LootLocker.Requests;
using UnityEngine;

namespace Project.Scripts.UI
{
    public struct LeaderboardEntryData
    {
        public int Rank;
        public string Username;
        public int Score;
    }

    /*
     * Gère le classement en ligne via LootLocker (compatible WebGL & PC)
     * avec sauvegarde automatique du meilleur score en local (PlayerPrefs)
     */
    public class LeaderboardManager : MonoBehaviour
    {
        [Header("Configuration LootLocker")]
        [Tooltip("Clé de ton leaderboard créée dans le dashboard LootLocker")]
        [SerializeField] private string leaderboardKey;
        [SerializeField] private int maxEntriesToDisplay = 10;

        private const string HighScoreKey = "Local_BestNetProfit";
        private const string PlayerNameKey = "Local_PlayerName";

        private bool isSessionActive;
        private bool hasSubmittedThisRun;

        public int LocalBestScore => PlayerPrefs.GetInt(HighScoreKey, int.MinValue);
        public string SavedPlayerName => PlayerPrefs.GetString(PlayerNameKey, "Gambler");
        public bool HasSubmittedThisRun => hasSubmittedThisRun;

        private void Start()
        {
            EnsureGuestSession(null);
        }

        private void EnsureGuestSession(Action<bool> onReady)
        {
            if (isSessionActive)
            {
                onReady?.Invoke(true);
                return;
            }

            LootLockerSDKManager.StartGuestSession(response =>
            {
                isSessionActive = response.success;
                onReady?.Invoke(response.success);
            });
        }

        public void SubmitScore(string playerName, int netProfit, Action<bool, string> onComplete = null)
        {
            if (hasSubmittedThisRun)
            {
                onComplete?.Invoke(false, "Score already submitted!");
                return;
            }

            string cleanName = string.IsNullOrWhiteSpace(playerName) ? "Gambler" : playerName.Trim();
            if (cleanName.Length > 16)
            {
                cleanName = cleanName.Substring(0, 16);
            }

            PlayerPrefs.SetString(PlayerNameKey, cleanName);
            if (!PlayerPrefs.HasKey(HighScoreKey) || netProfit > LocalBestScore)
            {
                PlayerPrefs.SetInt(HighScoreKey, netProfit);
            }
            PlayerPrefs.Save();

            hasSubmittedThisRun = true;

            EnsureGuestSession(ready =>
            {
                if (!ready)
                {
                    hasSubmittedThisRun = false;
                    onComplete?.Invoke(false, "Offline mode (saved locally)");
                    return;
                }

                LootLockerSDKManager.SetPlayerName(cleanName, _ =>
                {
                    LootLockerSDKManager.SubmitScore("", netProfit, leaderboardKey, response =>
                    {
                        if (response.success)
                        {
                            onComplete?.Invoke(true, "Score uploaded!");
                        }
                        else
                        {
                            hasSubmittedThisRun = false;
                            onComplete?.Invoke(false, "Upload failed, try again.");
                        }
                    });
                });
            });
        }

        public void FetchTopScores(Action<LeaderboardEntryData[]> onLoaded, Action<string> onError = null)
        {
            EnsureGuestSession(ready =>
            {
                if (!ready)
                {
                    onError?.Invoke("Offline");
                    return;
                }

                LootLockerSDKManager.GetScoreList(leaderboardKey, maxEntriesToDisplay, 0, response =>
                {
                    if (!response.success || response.items == null)
                    {
                        onError?.Invoke("Fetch failed");
                        return;
                    }

                    LeaderboardEntryData[] results = new LeaderboardEntryData[response.items.Length];
                    for (int i = 0; i < response.items.Length; i++)
                    {
                        var item = response.items[i];
                        string displayName = !string.IsNullOrWhiteSpace(item.player?.name)
                            ? item.player.name
                            : $"Gambler #{item.player?.id}";

                        results[i] = new LeaderboardEntryData
                        {
                            Rank = item.rank,
                            Username = displayName,
                            Score = item.score
                        };
                    }

                    onLoaded?.Invoke(results);
                });
            });
        }
    }
}