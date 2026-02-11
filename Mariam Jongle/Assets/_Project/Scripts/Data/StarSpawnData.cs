using UnityEngine;

namespace MariamJongle.Data
{
    /// <summary>
    /// Data struct describing a star spawn event from the pattern system.
    /// </summary>
    [System.Serializable]
    public struct StarSpawnData
    {
        public MemberType[] members;
        public float delay;
        public bool isSequential;
        public float sequenceInterval;
    }
}
