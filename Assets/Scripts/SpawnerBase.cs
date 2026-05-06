using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public abstract class SpawnerBase<TMovement> : MonoBehaviour where TMovement : MonoBehaviour
{
    [SerializeField] protected GameObject prefab;
    [SerializeField] protected SpawnConfig _config;
    [SerializeField] protected ScriptableObject gameDataProviderSO;
    protected IInGameDataProvider gameData => gameDataProviderSO as IInGameDataProvider;

    protected readonly List<GameObject> activeList = new List<GameObject>();
    protected float prevPosX;

    protected virtual void Start()
    {
        if (PoolManager.Instance == null)
        {
            Debug.LogError("PoolManagerインスタンスが存在しません");
            return;
        }

        if (PoolManager.Instance != null && prefab != null)
        {
            PoolManager.Instance.Preload(prefab, _config.MaxActive);
        }
    }

    internal void Enabled()
    {
        this.enabled = true;
        StartCoroutine(SpawnLoop());
    }

    protected virtual IEnumerator SpawnLoop()
    {
        while (this.enabled)
        {
            float wait = CalculateInterval();
            yield return new WaitForSeconds(wait);

            while (activeList.Count >= _config.MaxActive)
                yield return null;

            if (this.enabled)
                Spawn();
        }
    }

    protected abstract float CalculateInterval();

    protected virtual void Spawn()
    {
        if (prefab == null || activeList.Count >= _config.MaxActive) return;

        var obj = PoolManager.Instance.Get(prefab);
        if (obj == null) return;

        obj.transform.SetParent(transform, worldPositionStays: false);

        Vector3 initPos = CalculateSpawnPosition();
        obj.transform.position = initPos;

        // スポーン時の初期化処理
        var movement = obj.GetComponent<TMovement>();
        if (movement != null)
        {
            InitializeMovement(movement);
        }

        obj.SetActive(true);
        activeList.Add(obj);
    }

    protected abstract Vector3 CalculateSpawnPosition();

    protected abstract void InitializeMovement(TMovement movement);

    public void Despawn(GameObject obj)
    {
        PoolManager.Instance.Return(obj, prefab);
        activeList.Remove(obj);
    }

    internal void DespawnAll()
    {
        for (int i = activeList.Count - 1; i >= 0; i--)
        {
            Despawn(activeList[i]);
        }
    }
}