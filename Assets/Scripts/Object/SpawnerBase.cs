using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 障害物やアイテムを生成する基底クラス
public abstract class SpawnerBase : MonoBehaviour
{
    [SerializeField] protected GameObject prefab;
    [SerializeField] protected SpawnConfig _config;
    [SerializeField] private ScriptableObject gameDataProviderSO;
    protected IInGameDataProvider gameData => gameDataProviderSO as IInGameDataProvider;
    // アクティブ状態のオブジェクトのリスト
    protected readonly List<GameObject> activeList = new List<GameObject>();
    // 前回のX座標スポーン位置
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

    // ゲーム中定期的にスポーンさせる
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

    // 生成インターバルの計算
    protected abstract float CalculateInterval();

    // スポーン処理
    protected virtual void Spawn()
    {
        if (prefab == null || activeList.Count >= _config.MaxActive) return;

        var obj = PoolManager.Instance.Get(prefab);
        if (obj == null) return;
        
        // プレハブをスポナーの子オブジェクトにする
        obj.transform.SetParent(transform, worldPositionStays: false);

        // スポーン位置の算出
        Vector3 initPos = CalculateSpawnPosition();
        obj.transform.position = initPos;

        // 生成したオブジェクトのownerを設定
        if (obj.TryGetComponent<ObjectBase>(out var o))
            o.owner = this; 

        obj.SetActive(true);
        activeList.Add(obj);
    }

    protected abstract Vector3 CalculateSpawnPosition();

    public void Despawn(GameObject obj)
    {
        PoolManager.Instance.Return(obj, prefab);
        activeList.Remove(obj);
    }

    public void DespawnAll()
    {
        for (int i = activeList.Count - 1; i >= 0; i--)
        {
            Despawn(activeList[i]);
        }
    }
}