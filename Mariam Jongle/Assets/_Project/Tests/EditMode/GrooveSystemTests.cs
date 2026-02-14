using NUnit.Framework;
using UnityEngine;
using MariamJongle.Data;

namespace MariamJongle.Tests
{
    /// <summary>
    /// EditMode tests for GrooveSystem groove calculation, tier transitions,
    /// multiplier values, GrooveObjective tracking, RhythmPatternData, and DjembeData.
    /// Replicates pure logic to avoid MonoBehaviour dependency where needed.
    /// </summary>
    [TestFixture]
    public class GrooveSystemTests
    {
        // Mirror constants from GrooveSystem
        private const float PerfectBeatGain = 8f;
        private const float GoodBeatGain = 3f;
        private const float MissBeatLoss = 5f;
        private const float DecayPerBeat = 2f;

        private static readonly float[] DrainMultipliers = { 1.0f, 0.85f, 0.75f, 0.65f, 0.50f };
        private static readonly float[] ScoreMultipliers = { 1.0f, 1.1f, 1.25f, 1.5f, 2.0f };

        private float grooveLevel;

        [SetUp]
        public void SetUp()
        {
            grooveLevel = 0f;
        }

        private void ModifyGroove(float delta)
        {
            grooveLevel = Mathf.Clamp(grooveLevel + delta, 0f, 100f);
        }

        private int CalculateTier(float level)
        {
            if (level >= 100f) return 4;
            if (level >= 75f) return 3;
            if (level >= 50f) return 2;
            if (level >= 25f) return 1;
            return 0;
        }

        // ==================== Groove Core Tests ====================

        [Test]
        public void GrooveStartsAtZero()
        {
            Assert.AreEqual(0f, grooveLevel, 0.001f);
        }

        [Test]
        public void PerfectBeat_IncreasesGrooveBy8()
        {
            ModifyGroove(PerfectBeatGain);
            Assert.AreEqual(8f, grooveLevel, 0.001f);
        }

        [Test]
        public void GoodBeat_IncreasesGrooveBy3()
        {
            ModifyGroove(GoodBeatGain);
            Assert.AreEqual(3f, grooveLevel, 0.001f);
        }

        [Test]
        public void MissBeat_DecreasesGrooveBy5()
        {
            grooveLevel = 20f;
            ModifyGroove(-MissBeatLoss);
            Assert.AreEqual(15f, grooveLevel, 0.001f);
        }

        [Test]
        public void Decay_DecreasesGrooveBy2()
        {
            grooveLevel = 10f;
            ModifyGroove(-DecayPerBeat);
            Assert.AreEqual(8f, grooveLevel, 0.001f);
        }

        [Test]
        public void GrooveLevel_ClampedAt0()
        {
            grooveLevel = 3f;
            ModifyGroove(-10f);
            Assert.AreEqual(0f, grooveLevel, 0.001f);
        }

        [Test]
        public void GrooveLevel_ClampedAt100()
        {
            grooveLevel = 98f;
            ModifyGroove(10f);
            Assert.AreEqual(100f, grooveLevel, 0.001f);
        }

        // ==================== Tier Transition Tests ====================

        [Test]
        public void TierTransition_0To1_At25()
        {
            Assert.AreEqual(0, CalculateTier(24f));
            Assert.AreEqual(1, CalculateTier(25f));
        }

        [Test]
        public void TierTransition_1To2_At50()
        {
            Assert.AreEqual(1, CalculateTier(49f));
            Assert.AreEqual(2, CalculateTier(50f));
        }

        [Test]
        public void TierTransition_2To3_At75()
        {
            Assert.AreEqual(2, CalculateTier(74f));
            Assert.AreEqual(3, CalculateTier(75f));
        }

        [Test]
        public void TierTransition_3To4_At100()
        {
            Assert.AreEqual(3, CalculateTier(99f));
            Assert.AreEqual(4, CalculateTier(100f));
        }

        [Test]
        public void Tier0_AtZero()
        {
            Assert.AreEqual(0, CalculateTier(0f));
        }

        // ==================== Multiplier Tests ====================

        [Test]
        public void DrainMultiplier_Tier0_Returns1()
        {
            Assert.AreEqual(1.0f, DrainMultipliers[0], 0.001f);
        }

        [Test]
        public void DrainMultiplier_Tier1_Returns085()
        {
            Assert.AreEqual(0.85f, DrainMultipliers[1], 0.001f);
        }

        [Test]
        public void DrainMultiplier_Tier2_Returns075()
        {
            Assert.AreEqual(0.75f, DrainMultipliers[2], 0.001f);
        }

        [Test]
        public void DrainMultiplier_Tier3_Returns065()
        {
            Assert.AreEqual(0.65f, DrainMultipliers[3], 0.001f);
        }

        [Test]
        public void DrainMultiplier_Tier4_Returns050()
        {
            Assert.AreEqual(0.50f, DrainMultipliers[4], 0.001f);
        }

        [Test]
        public void ScoreMultiplier_Tier0_Returns1()
        {
            Assert.AreEqual(1.0f, ScoreMultipliers[0], 0.001f);
        }

        [Test]
        public void ScoreMultiplier_Tier4_Returns2()
        {
            Assert.AreEqual(2.0f, ScoreMultipliers[4], 0.001f);
        }

        [Test]
        public void GetDrainMultiplier_CorrectPerTier()
        {
            Assert.AreEqual(1.0f, DrainMultipliers[0], 0.001f);
            Assert.AreEqual(0.85f, DrainMultipliers[1], 0.001f);
            Assert.AreEqual(0.75f, DrainMultipliers[2], 0.001f);
            Assert.AreEqual(0.65f, DrainMultipliers[3], 0.001f);
            Assert.AreEqual(0.50f, DrainMultipliers[4], 0.001f);
        }

        [Test]
        public void GetScoreMultiplier_CorrectPerTier()
        {
            Assert.AreEqual(1.0f, ScoreMultipliers[0], 0.001f);
            Assert.AreEqual(1.1f, ScoreMultipliers[1], 0.001f);
            Assert.AreEqual(1.25f, ScoreMultipliers[2], 0.001f);
            Assert.AreEqual(1.5f, ScoreMultipliers[3], 0.001f);
            Assert.AreEqual(2.0f, ScoreMultipliers[4], 0.001f);
        }

        // ==================== Flow State Tests ====================

        [Test]
        public void FlowState_ActivatesAtTier4()
        {
            int tier = CalculateTier(100f);
            Assert.AreEqual(4, tier);
            bool isFlowState = (tier == 4);
            Assert.IsTrue(isFlowState);
        }

        // ==================== Compound Scenario Tests ====================

        [Test]
        public void MultiplePerfectBeats_ReachTier1()
        {
            for (int i = 0; i < 4; i++)
                ModifyGroove(PerfectBeatGain);

            Assert.AreEqual(32f, grooveLevel, 0.001f);
            Assert.AreEqual(1, CalculateTier(grooveLevel));
        }

        [Test]
        public void MixedBeats_CorrectGroove()
        {
            for (int i = 0; i < 3; i++)
                ModifyGroove(PerfectBeatGain);
            ModifyGroove(-MissBeatLoss);

            Assert.AreEqual(19f, grooveLevel, 0.001f);
            Assert.AreEqual(0, CalculateTier(grooveLevel));
        }

        [Test]
        public void AddDirectGroove_WorksCorrectly()
        {
            grooveLevel = 50f;
            ModifyGroove(15f);
            Assert.AreEqual(65f, grooveLevel, 0.001f);
        }

        // ==================== Minimum Groove Tests ====================

        [Test]
        public void MinimumGroove_Enforced()
        {
            // Simulates DjembeData.minimumGroove = 25f
            float minGroove = 25f;
            grooveLevel = 30f;
            float delta = -20f;
            grooveLevel = Mathf.Clamp(grooveLevel + delta, minGroove, 100f);
            Assert.AreEqual(25f, grooveLevel, 0.001f);
        }

        // ==================== RhythmPatternData Tests ====================

        [Test]
        public void RhythmPattern_IsTapBeat_ModuloWorks()
        {
            var pattern = ScriptableObject.CreateInstance<RhythmPatternData>();
            pattern.beats = new bool[] { true, false, true, true };

            Assert.IsTrue(pattern.IsTapBeat(0));   // T
            Assert.IsFalse(pattern.IsTapBeat(1));  // -
            Assert.IsTrue(pattern.IsTapBeat(2));   // T
            Assert.IsTrue(pattern.IsTapBeat(3));   // T
            // Modulo wraps
            Assert.IsTrue(pattern.IsTapBeat(4));   // wraps to 0 → T
            Assert.IsFalse(pattern.IsTapBeat(5));  // wraps to 1 → -
            Assert.IsTrue(pattern.IsTapBeat(6));   // wraps to 2 → T

            Object.DestroyImmediate(pattern);
        }

        [Test]
        public void RhythmPattern_NullPattern_AlwaysTap()
        {
            var pattern = ScriptableObject.CreateInstance<RhythmPatternData>();
            pattern.beats = null;

            Assert.IsTrue(pattern.IsTapBeat(0));
            Assert.IsTrue(pattern.IsTapBeat(5));
            Assert.IsTrue(pattern.IsTapBeat(100));

            Object.DestroyImmediate(pattern);
        }

        [Test]
        public void RhythmPattern_EmptyBeats_AlwaysTap()
        {
            var pattern = ScriptableObject.CreateInstance<RhythmPatternData>();
            pattern.beats = new bool[0];

            Assert.IsTrue(pattern.IsTapBeat(0));
            Assert.IsTrue(pattern.IsTapBeat(3));

            Object.DestroyImmediate(pattern);
        }

        [Test]
        public void RhythmPattern_Length_ReturnsCorrect()
        {
            var pattern = ScriptableObject.CreateInstance<RhythmPatternData>();
            pattern.beats = new bool[] { true, false, true };
            Assert.AreEqual(3, pattern.Length);

            pattern.beats = null;
            Assert.AreEqual(1, pattern.Length);

            Object.DestroyImmediate(pattern);
        }

        // ==================== GrooveObjective Tests ====================

        [Test]
        public void GrooveObjective_MaintainAbove_TracksCorrectly()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.MaintainAbove;
            obj.grooveThreshold = 50f;
            obj.targetDuration = 10f;
            obj.ResetTracking();

            // 5 seconds at 60% groove (above 50% threshold)
            for (int i = 0; i < 5; i++)
                obj.UpdateTracking(60f, 1f);

            Assert.AreEqual(5f, obj.maintainTimer, 0.001f);

            // 2 seconds at 30% groove (below threshold) — no additional time
            for (int i = 0; i < 2; i++)
                obj.UpdateTracking(30f, 1f);

            Assert.AreEqual(5f, obj.maintainTimer, 0.001f);

            // 5 more seconds above threshold
            for (int i = 0; i < 5; i++)
                obj.UpdateTracking(80f, 1f);

            Assert.AreEqual(10f, obj.maintainTimer, 0.001f);

            var state = new GameplayState();
            Assert.IsTrue(obj.IsCompleted(state));
            Assert.AreEqual(1f, obj.GetProgress(state), 0.001f);

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_FlowState_CountsCorrectly()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.ReachFlowState;
            obj.targetCount = 3;
            obj.ResetTracking();

            var state = new GameplayState();

            obj.RecordFlowState();
            Assert.AreEqual(1, obj.flowStateCount);
            Assert.AreEqual(1f / 3f, obj.GetProgress(state), 0.001f);

            obj.RecordFlowState();
            obj.RecordFlowState();
            Assert.AreEqual(3, obj.flowStateCount);
            Assert.IsTrue(obj.IsCompleted(state));

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_AverageGroove_TracksCorrectly()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.AverageGroove;
            obj.grooveThreshold = 60f;
            obj.ResetTracking();

            // Average of 40, 60, 80 = 60
            obj.UpdateTracking(40f, 0.016f);
            obj.UpdateTracking(60f, 0.016f);
            obj.UpdateTracking(80f, 0.016f);

            float avg = obj.grooveSum / obj.grooveSamples;
            Assert.AreEqual(60f, avg, 0.001f);

            var state = new GameplayState();
            // 60/60 = 1.0 → completed
            Assert.AreEqual(1f, obj.GetProgress(state), 0.001f);
            Assert.IsTrue(obj.IsCompleted(state));

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_PerfectBeats_TracksCorrectly()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.PerfectBeats;
            obj.targetCount = 5;
            obj.ResetTracking();

            for (int i = 0; i < 5; i++)
                obj.RecordPerfectBeat();

            var state = new GameplayState();
            Assert.AreEqual(5, obj.perfectBeatCount);
            Assert.IsTrue(obj.IsCompleted(state));

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_ChainCombos_TracksCorrectly()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.ChainCombos;
            obj.targetCount = 2;
            obj.ResetTracking();

            obj.RecordChainCombo();
            var state = new GameplayState();
            Assert.AreEqual(0.5f, obj.GetProgress(state), 0.001f);

            obj.RecordChainCombo();
            Assert.IsTrue(obj.IsCompleted(state));

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_Progress_Returns1WhenComplete()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.PerfectBeats;
            obj.targetCount = 3;
            obj.ResetTracking();

            // Exceed target
            for (int i = 0; i < 5; i++)
                obj.RecordPerfectBeat();

            var state = new GameplayState();
            // Clamped to 1.0
            Assert.AreEqual(1f, obj.GetProgress(state), 0.001f);

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_ResetTracking_ClearsAll()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();
            obj.condition = GrooveObjective.GrooveCondition.MaintainAbove;
            obj.grooveThreshold = 50f;
            obj.targetDuration = 10f;

            obj.UpdateTracking(80f, 5f);
            obj.RecordFlowState();
            obj.RecordPerfectBeat();
            obj.RecordChainCombo();

            obj.ResetTracking();

            Assert.AreEqual(0f, obj.maintainTimer, 0.001f);
            Assert.AreEqual(0, obj.flowStateCount);
            Assert.AreEqual(0f, obj.grooveSum, 0.001f);
            Assert.AreEqual(0, obj.grooveSamples);
            Assert.AreEqual(0, obj.perfectBeatCount);
            Assert.AreEqual(0, obj.chainComboCount);

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_DifficultyContribution_CorrectPerCondition()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();

            obj.condition = GrooveObjective.GrooveCondition.MaintainAbove;
            Assert.AreEqual(0.7f, obj.GetDifficultyContribution(), 0.001f);

            obj.condition = GrooveObjective.GrooveCondition.ReachFlowState;
            Assert.AreEqual(0.9f, obj.GetDifficultyContribution(), 0.001f);

            obj.condition = GrooveObjective.GrooveCondition.AverageGroove;
            Assert.AreEqual(0.5f, obj.GetDifficultyContribution(), 0.001f);

            obj.condition = GrooveObjective.GrooveCondition.PerfectBeats;
            Assert.AreEqual(0.6f, obj.GetDifficultyContribution(), 0.001f);

            obj.condition = GrooveObjective.GrooveCondition.ChainCombos;
            Assert.AreEqual(0.8f, obj.GetDifficultyContribution(), 0.001f);

            Object.DestroyImmediate(obj);
        }

        [Test]
        public void GrooveObjective_GetObjectiveText_ReturnsDescription()
        {
            var obj = ScriptableObject.CreateInstance<GrooveObjective>();

            obj.condition = GrooveObjective.GrooveCondition.MaintainAbove;
            obj.grooveThreshold = 60f;
            obj.targetDuration = 20f;
            Assert.IsTrue(obj.GetObjectiveText().Contains("60"));
            Assert.IsTrue(obj.GetObjectiveText().Contains("20"));

            obj.condition = GrooveObjective.GrooveCondition.ReachFlowState;
            obj.targetCount = 2;
            Assert.IsTrue(obj.GetObjectiveText().Contains("Flow State"));
            Assert.IsTrue(obj.GetObjectiveText().Contains("2"));

            Object.DestroyImmediate(obj);
        }

        // ==================== DjembeData Tests ====================

        [Test]
        public void DjembeData_PerfectWindowBonus_AppliesCorrectly()
        {
            var djembe = ScriptableObject.CreateInstance<DjembeData>();
            djembe.perfectWindowBonus = 0.02f;

            float basePerfectWindow = 0.100f;
            float effective = basePerfectWindow + djembe.perfectWindowBonus;
            Assert.AreEqual(0.12f, effective, 0.001f);

            Object.DestroyImmediate(djembe);
        }

        [Test]
        public void DjembeData_DecayReduction_AppliesCorrectly()
        {
            var djembe = ScriptableObject.CreateInstance<DjembeData>();
            djembe.decayReduction = 20f; // 20%

            float baseDecay = DecayPerBeat; // 2f
            float effective = baseDecay * (1f - djembe.decayReduction / 100f);
            Assert.AreEqual(1.6f, effective, 0.001f);

            Object.DestroyImmediate(djembe);
        }

        [Test]
        public void DjembeData_MinimumGroove_Enforced()
        {
            var djembe = ScriptableObject.CreateInstance<DjembeData>();
            djembe.minimumGroove = 25f;

            // Simulate ModifyGroove with minimum groove
            float groove = 30f;
            float delta = -20f;
            groove = Mathf.Clamp(groove + delta, djembe.minimumGroove, 100f);
            Assert.AreEqual(25f, groove, 0.001f);

            // Cannot go below minimum even with large loss
            groove = 25f;
            delta = -50f;
            groove = Mathf.Clamp(groove + delta, djembe.minimumGroove, 100f);
            Assert.AreEqual(25f, groove, 0.001f);

            Object.DestroyImmediate(djembe);
        }

        [Test]
        public void DjembeData_FlowStateDurationBonus_AppliesCorrectly()
        {
            var djembe = ScriptableObject.CreateInstance<DjembeData>();
            djembe.flowStateDurationBonus = 3f;

            float baseFlowDuration = 5f;
            float effective = baseFlowDuration + djembe.flowStateDurationBonus;
            Assert.AreEqual(8f, effective, 0.001f);

            Object.DestroyImmediate(djembe);
        }

        [Test]
        public void DjembeData_DefaultDjembe_HasNoBonus()
        {
            var djembe = ScriptableObject.CreateInstance<DjembeData>();

            Assert.AreEqual(0f, djembe.perfectWindowBonus, 0.001f);
            Assert.AreEqual(0f, djembe.decayReduction, 0.001f);
            Assert.AreEqual(0f, djembe.perfectScoreBonus, 0.001f);
            Assert.AreEqual(0f, djembe.flowStateDurationBonus, 0.001f);
            Assert.AreEqual(0f, djembe.minimumGroove, 0.001f);

            Object.DestroyImmediate(djembe);
        }
    }
}
