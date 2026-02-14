using UnityEngine;
using DG.Tweening;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Initialises DOTween at application boot.
    /// Attach to a persistent GameObject in the _Preload / Boot scene.
    /// </summary>
    public class DOTweenConfig : MonoBehaviour
    {
        [Header("DOTween Settings")]
        [SerializeField] private int tweenCapacity = 200;
        [SerializeField] private int sequenceCapacity = 50;
        [SerializeField] private bool recycleAllByDefault = true;
        [SerializeField] private bool useSafeMode = true;

        private void Awake()
        {
            DOTween.Init(recycleAllByDefault, useSafeMode)
                .SetCapacity(tweenCapacity, sequenceCapacity);

            DOTween.defaultEaseType = Ease.OutQuad;
            DOTween.defaultAutoPlay = AutoPlay.All;
            DOTween.defaultUpdateType = UpdateType.Normal;
            DOTween.defaultTimeScaleIndependent = false;
        }

        private void OnDestroy()
        {
            DOTween.KillAll();
        }
    }
}
