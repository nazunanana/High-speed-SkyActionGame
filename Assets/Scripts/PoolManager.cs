using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    readonly Dictionary<int, Queue<GameObject>> pools = new Dictionary<int, Queue<GameObject>>();
    Transform poolParent;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        poolParent = new GameObject("Pools").transform;
        poolParent.SetParent(transform, false);
    }

    // プレハブ生成・キューに格納
    public void Preload(GameObject prefab, int count)
    {
        if (prefab == null) return;
        int id = prefab.GetInstanceID();
        if (!pools.ContainsKey(id)) pools[id] = new Queue<GameObject>();
        var queue = pools[id];

        for (int i = 0; i < count; i++)
        {
            var obj = Instantiate(prefab, poolParent);
            obj.SetActive(false);
            queue.Enqueue(obj);
        }
    }

    // 
    public GameObject Get(GameObject prefab)
    {
        if (prefab == null) return null;
        int id = prefab.GetInstanceID();

        if (pools.TryGetValue(id, out var queue) && queue.Count > 0)
        {
            var obj = queue.Dequeue();
            return obj;
        }
        return null;
        // else
        // {
        //     var obj = Instantiate(prefab, poolParent);
        //     obj.SetActive(false);
        //     return obj;
        // }
    }

    public void Return(GameObject obj, GameObject prefab = null)
    {
        if (obj == null) return;

        obj.SetActive(false);
        obj.transform.SetParent(poolParent, worldPositionStays: false);

        if (prefab == null)
        {
            // try to infer prefab: if object has a component storing it, skip here.
            return;
        }

        int id = prefab.GetInstanceID();
        if (!pools.ContainsKey(id)) pools[id] = new Queue<GameObject>();
        pools[id].Enqueue(obj);
    }
}
