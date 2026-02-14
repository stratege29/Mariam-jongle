using UnityEngine;
using MariamJongle.Core;

namespace MariamJongle.Gameplay
{
    /// <summary>
    /// Detects pied → tete → epaule chain sequences.
    /// Awards bonus points and groove when the chain is completed,
    /// with extra rewards if all taps were on-beat (Chain Parfaite).
    /// Consecutive chains multiply the bonus.
    /// </summary>
    public class ChainComboTracker : Singleton<ChainComboTracker>
    {
        [Header("Chain Settings")]
        [SerializeField] private int chainBonusBase = 500;
        [SerializeField] private float chainGrooveBonus = 15f;
        [SerializeField] private float chainTimeout = 2f;

        private static readonly string[] ChainSequence = { "pied", "tete", "epaule" };

        private int chainProgress;
        private int chainMultiplier;
        private float lastChainTapTime;
        private bool[] tapsOnBeat = new bool[3];

        private void OnEnable()
        {
            GameEvents.OnButtonPressed += HandleButtonPressed;
        }

        private void OnDisable()
        {
            GameEvents.OnButtonPressed -= HandleButtonPressed;
        }

        private void Update()
        {
            if (chainProgress > 0 && Time.time - lastChainTapTime > chainTimeout)
            {
                ResetChain();
            }
        }

        private void HandleButtonPressed(string member)
        {
            if (member == "bonus" || member == "djembe") return;

            string expectedMember = ChainSequence[chainProgress];

            if (member == expectedMember)
            {
                lastChainTapTime = Time.time;

                bool isOnBeat = false;
                if (BeatTracker.Instance != null)
                {
                    string acc = BeatTracker.Instance.EvaluateTapAccuracy();
                    isOnBeat = (acc == "perfect" || acc == "good");
                }
                tapsOnBeat[chainProgress] = isOnBeat;

                chainProgress++;

                if (chainProgress >= ChainSequence.Length)
                {
                    CompleteChain();
                }
            }
            else
            {
                // Wrong member: reset, but restart if this tap is "pied"
                ResetChain();
                if (member == ChainSequence[0])
                {
                    chainProgress = 1;
                    lastChainTapTime = Time.time;
                    tapsOnBeat[0] = BeatTracker.Instance != null
                        && BeatTracker.Instance.EvaluateTapAccuracy() != "miss";
                }
            }
        }

        private void CompleteChain()
        {
            chainMultiplier++;

            int onBeatCount = 0;
            foreach (bool b in tapsOnBeat)
                if (b) onBeatCount++;

            bool isPerfectChain = onBeatCount == 3;

            // Points: base * multiplier, +50% if all on-beat
            int points = chainBonusBase * chainMultiplier;
            if (isPerfectChain)
            {
                points = Mathf.RoundToInt(points * 1.5f);
            }

            if (ScoreSystem.Instance != null)
            {
                string label = isPerfectChain
                    ? $"CHAIN PARFAITE x{chainMultiplier * 3}!"
                    : $"CHAIN x{chainMultiplier * 3}!";
                ScoreSystem.Instance.AddScore(points, label);
            }

            if (GrooveSystem.Instance != null)
            {
                float grooveGain = chainGrooveBonus * (isPerfectChain ? 1.5f : 1f);
                GrooveSystem.Instance.AddDirectGroove(grooveGain);
            }

            GameEvents.FireChainCombo(chainMultiplier * 3, isPerfectChain);

            // Reset progress but keep multiplier for consecutive chains
            chainProgress = 0;
            tapsOnBeat = new bool[3];
        }

        private void ResetChain()
        {
            chainProgress = 0;
            chainMultiplier = 0;
            tapsOnBeat = new bool[3];
        }

        public void ResetState()
        {
            ResetChain();
        }
    }
}
