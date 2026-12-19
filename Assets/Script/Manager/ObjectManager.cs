using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance { get; private set; }

    private readonly Dictionary<GameObject, Queue<GameObject>> _pools = new();
    private readonly Dictionary<GameObject, GameObject> _active = new();
    private Transform _poolRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        var root = new GameObject("Object Pool");
        root.SetActive(false);
        root.transform.SetParent(transform, false);
        _poolRoot = root.transform;
    }

    private Queue<GameObject> GetPool(GameObject prefab)
    {
        if (!_pools.TryGetValue(prefab, out var pool))
        {
            pool = new Queue<GameObject>();
            _pools.Add(prefab, pool);
        }

        return pool;
    }

    private GameObject Create(GameObject prefab)
    {
        var instance = Instantiate(prefab, _poolRoot);
        instance.SetActive(false);
        return instance;
    }

    public void Prewarm(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;

        var pool = GetPool(prefab);

        for (int i = 0; i < count; i++)
            pool.Enqueue(Create(prefab));
    }

    public GameObject Spawn(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation,
        Transform parent = null,
        bool activate = true)
    {
        if (prefab == null) return null;

        var pool = GetPool(prefab);
        GameObject instance = null;

        while (pool.Count > 0 && instance == null)
            instance = pool.Dequeue();

        if (instance == null)
            instance = Create(prefab);

        instance.transform.SetParent(parent, false);
        instance.transform.localScale = prefab.transform.localScale;
        instance.transform.SetPositionAndRotation(position, rotation);

        _active.Add(instance, prefab);

        if (activate)
            instance.SetActive(true);

        return instance;
    }

    public T Spawn<T>(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation,
        Transform parent = null,
        bool activate = true)
        where T : Component
    {
        var instance = Spawn(prefab, position, rotation, parent, false);

        if (instance == null) return null;

        if (!instance.TryGetComponent<T>(out var component))
        {
            Despawn(instance);
            return null;
        }

        if (activate)
            instance.SetActive(true);

        return component;
    }

    public bool Despawn(GameObject instance)
    {
        if (instance == null ||
            !_active.TryGetValue(instance, out var prefab))
            return false;

        _active.Remove(instance);
        instance.SetActive(false);

        if (instance == null) return true;

        if (prefab == null)
        {
            Destroy(instance);
            return true;
        }

        instance.transform.SetParent(_poolRoot, false);
        GetPool(prefab).Enqueue(instance);

        return true;
    }

    public void DespawnAll()
    {
        var snapshot = new List<GameObject>(_active.Keys);

        foreach (var instance in snapshot)
        {
            if (instance == null)
                _active.Remove(instance);
            else
                Despawn(instance);
        }
    }

    public void ClearPool(GameObject prefab)
    {
        if (prefab == null ||
            !_pools.TryGetValue(prefab, out var pool))
            return;

        _pools.Remove(prefab);

        while (pool.Count > 0)
        {
            var instance = pool.Dequeue();

            if (instance != null)
                Destroy(instance);
        }
    }

    public void ClearAllPools()
    {
        foreach (var pool in _pools.Values)
        {
            while (pool.Count > 0)
            {
                var instance = pool.Dequeue();

                if (instance != null)
                    Destroy(instance);
            }
        }

        _pools.Clear();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Instance = null;

        foreach (var instance in _active.Keys)
            if (instance != null)
                Destroy(instance);

        _active.Clear();
        ClearAllPools();

        if (_poolRoot != null)
            Destroy(_poolRoot.gameObject);
    }
}