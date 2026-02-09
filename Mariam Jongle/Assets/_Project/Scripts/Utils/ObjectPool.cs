using UnityEngine;
using System.Collections.Generic;

namespace MariamJongle.Utils
{
    /// <summary>
    /// Generic object pool for reusing GameObjects (VFX, popups, projectiles).
    /// Avoids runtime Instantiate/Destroy overhead.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [Header("Pool Configuration")]
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 10;
        [SerializeField] private bool expandable = true;
        [SerializeField] private Transform poolParent;

        private Queue<GameObject> available = new Queue<GameObject>();
        private List<GameObject> all = new List<GameObject>();

        private void Awake()
        {
            if (poolParent == null)
                poolParent = transform;

            Prewarm();
        }

        /// <summary>
        /// Pre-instantiate objects to avoid runtime allocation.
        /// </summary>
        public void Prewarm()
        {
            for (int i = 0; i < initialSize; i++)
            {
                CreateNewObject();
            }
        }

        /// <summary>
        /// Get an object from the pool. Returns null if pool is empty and not expandable.
        /// </summary>
        public GameObject Get()
        {
            GameObject obj;

            if (available.Count > 0)
            {
                obj = available.Dequeue();

                // Handle destroyed objects
                if (obj == null)
                {
                    return expandable ? CreateAndActivate() : null;
                }
            }
            else if (expandable)
            {
                obj = CreateAndActivate();
                return obj;
            }
            else
            {
                return null;
            }

            obj.SetActive(true);
            return obj;
        }

        /// <summary>
        /// Return an object to the pool.
        /// </summary>
        public void Return(GameObject obj)
        {
            if (obj == null) return;

            obj.SetActive(false);
            obj.transform.SetParent(poolParent);
            available.Enqueue(obj);
        }

        /// <summary>
        /// Return an object after a delay.
        /// </summary>
        public void ReturnDelayed(GameObject obj, float delay)
        {
            if (obj == null) return;
            StartCoroutine(ReturnAfterDelay(obj, delay));
        }

        /// <summary>
        /// Return all active objects to the pool.
        /// </summary>
        public void ReturnAll()
        {
            foreach (var obj in all)
            {
                if (obj != null && obj.activeSelf)
                {
                    Return(obj);
                }
            }
        }

        public int AvailableCount => available.Count;
        public int TotalCount => all.Count;

        private void CreateNewObject()
        {
            if (prefab == null) return;

            GameObject obj = Instantiate(prefab, poolParent);
            obj.SetActive(false);
            available.Enqueue(obj);
            all.Add(obj);
        }

        private GameObject CreateAndActivate()
        {
            if (prefab == null) return null;

            GameObject obj = Instantiate(prefab, poolParent);
            obj.SetActive(true);
            all.Add(obj);
            return obj;
        }

        private System.Collections.IEnumerator ReturnAfterDelay(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            Return(obj);
        }
    }
}
