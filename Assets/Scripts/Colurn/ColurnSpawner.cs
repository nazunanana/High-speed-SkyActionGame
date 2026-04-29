using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 柱(障害物)を生成するスクリプト
public class ColurnSpawner : MonoBehaviour
{
    [SerializeField] private GameObject colurnPrefab;
    [SerializeField] private ColurnParam _param;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    private float prevPosX;

    private readonly List<GameObject> activeList = new List<GameObject>();

    void Start()
    {
        if (PoolManager.Instance == null)
        {
            Debug.LogError("PoolManagerインスタンスが存在しません");
        }

        if (PoolManager.Instance != null && colurnPrefab != null)
        {
            // スタート時にプレハブを上限分生成しておく
            PoolManager.Instance.Preload(colurnPrefab, _param.MaxActive);
        }
    }

    internal void Enabled()
    {
        this.enabled = true;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (this.enabled)
        {
            float wait;
            if (_gameData.Speed > 1.0f)
                wait = Random.Range(_param.MinInterval / _gameData.Speed / 1.2f, _param.MaxInterval / _gameData.Speed / 1.2f);
            else if (_gameData.Speed < 0.6f)
                wait = Random.Range(_param.MinInterval / 0.6f, _param.MaxInterval / 0.6f);
            else
                wait = Random.Range(_param.MinInterval, _param.MaxInterval);
            yield return new WaitForSeconds(wait);

            while (activeList.Count >= _param.MaxActive) // すでに上限分アクティブになってる場合は待機
                yield return null;
            if(this.enabled)
                Spawn();
        }
    }

    private void Spawn()
    {
        if (colurnPrefab == null) return;

        if (activeList.Count >= _param.MaxActive) return;

        var obj = PoolManager.Instance.Get(colurnPrefab); // キューから非アクティブなプレハブを得る
        if (obj == null) return;

        obj.transform.SetParent(transform, worldPositionStays: false); // ColurnSpawnerオブジェクトの子になるようにする

        float tempPosX;
        while (true)
        {
            // 全範囲から抽選
            tempPosX = Random.Range(-1 * _param.InitPosXRange, _param.InitPosXRange);

            // 禁止範囲（prevPos ± smallRange）の外側かどうかを判定
            // prevPos - smallRange < pos < prevPos + smallRange 以外ならOK
            if (tempPosX < prevPosX - _param.ExceptionRange || tempPosX > prevPosX + _param.ExceptionRange)
            {
                break; // 範囲外ならループを抜ける
            }
        }

        // スポーン前に初期位置に移動させる
        Vector3 initPos = new Vector3(tempPosX, _param.InitPosY, _param.InitPosZ);

        prevPosX = tempPosX; // 次フレームのために保存

        obj.transform.position = initPos; // 初期位置設定

        // スポーン時の初期化処理
        var pr = obj.GetComponent<ColurnMovement>();
        if (pr != null)
        {
            pr.ownerSpawner = this;
            pr.originalPrefab = colurnPrefab;
            //pr.OnSpawn();
        }

        obj.SetActive(true);
        activeList.Add(obj);
    }

    public void Despawn(GameObject obj)
    {
        PoolManager.Instance.Return(obj, colurnPrefab);
        activeList.Remove(obj);
    }

    internal void DespawnAll()
    {
        for(int i = activeList.Count - 1; i >= 0; i--)
        {
            Despawn(activeList[i]);
        }
    }
}
