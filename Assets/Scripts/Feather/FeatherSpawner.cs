using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

// 羽（アイテム）を生成するスクリプト
public class FeatherSpawner : MonoBehaviour
{
    [SerializeField] private GameObject featherPrefab;
    [SerializeField] private FeatherParam _param;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    private float prevPosX;
    private float _minInterval;
    private float _maxInterval;

    List<GameObject> activeList = new List<GameObject>();

    void Start()
    {
        if (PoolManager.Instance == null)
        {
            Debug.LogError("PoolManagerインスタンスが存在しません");
        }

        if (PoolManager.Instance != null && featherPrefab != null)
        {
            // スタート時にプレハブを上限分生成しておく
            PoolManager.Instance.Preload(featherPrefab, _param.MaxActive);
        }
        _minInterval = _param.MinInterval;
        _maxInterval = _param.MaxInterval;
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
            if (_gameData.Speed > 1)
            {
                _minInterval *= _gameData.Speed + 1.4f;
                _maxInterval *= _gameData.Speed + 1.4f;
            }
            else
            {
                _minInterval = _param.MinInterval;
                _maxInterval = _param.MaxInterval;
            }
            float wait = Random.Range(_param.MinInterval, _param.MaxInterval);
            yield return new WaitForSeconds(wait);

            while (activeList.Count >= _param.MaxActive && !(_gameData.Speed >= _gameData.MaxSpeed)) // すでに上限分アクティブになってる場合は待機
                yield return null;

            if (this.enabled)
                Spawn();
        }
    }

    private void Spawn()
    {
        if (featherPrefab == null) return;

        if (activeList.Count >= _param.MaxActive) return;

        var obj = PoolManager.Instance.Get(featherPrefab); // キューから非アクティブなプレハブを得る
        if (obj == null) return;

        obj.transform.SetParent(transform, worldPositionStays: false); // Spawnerオブジェクトの子になるようにする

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
        float tempPosY = Random.Range(_param.MinInitPosY, _param.MaxInitPosY);

        // スポーン前に初期位置に移動させる
        Vector3 initPos = new Vector3(tempPosX, tempPosY, _param.InitPosZ);

        prevPosX = tempPosX; // 次フレームのために保存

        obj.transform.position = initPos; // 初期位置設定

        // スポーン時の初期化処理
        var pr = obj.GetComponent<FeatherMovement>();
        if (pr != null)
        {
            pr.ownerSpawner = this;
            pr.originalPrefab = featherPrefab;
            //pr.OnSpawn();
        }

        obj.SetActive(true);
        activeList.Add(obj);
    }

    public void Despawn(GameObject obj)
    {
        PoolManager.Instance.Return(obj, featherPrefab);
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
