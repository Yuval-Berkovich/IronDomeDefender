using System.Collections.Generic;
using UnityEngine;

namespace IronDome.Core
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 10;
        [SerializeField] private Transform poolParent;

        private readonly Queue<GameObject> _available = new();
        private readonly List<GameObject> _all = new();

        private void Awake()
        {
            if (poolParent == null)
                poolParent = transform;

            if (prefab == null)
            {
                Debug.LogWarning($"[ObjectPool] No prefab assigned on {gameObject.name}. Pool will create on demand if prefab is set later.");
                return;
            }

            for (int i = 0; i < initialSize; i++)
                CreateInstance();
        }

        public void SetPrefab(GameObject newPrefab)
        {
            if (prefab == null)
                prefab = newPrefab;
        }

        private GameObject CreateInstance()
        {
            var obj = Instantiate(prefab, poolParent);
            obj.SetActive(false);
            _available.Enqueue(obj);
            _all.Add(obj);
            return obj;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject obj = _available.Count > 0 ? _available.Dequeue() : CreateInstance();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
            return obj;
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            _available.Enqueue(obj);
        }

        public void ReturnAll()
        {
            foreach (var obj in _all)
            {
                obj.SetActive(false);
                if (!_available.Contains(obj))
                    _available.Enqueue(obj);
            }
        }
    }
}
