using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 柱(障害物)を生成するスクリプト
public class ColurnSpawner : MonoBehaviour
{
    [SerializeField]private GameObject colurnPrefab;
    [SerializeField] private ColurnParam _param;
    //private GameObject[] prefabs;
    //private bool reuseWhenFull = false;
    //private Transform parentTransform;
    //private Vector3 spawnOffset = Vector3.zero;

    List<GameObject> activeList = new List<GameObject>();

    void Start()
    {
        if (PoolManager.Instance == null)
        {
            Debug.LogError("PoolManagerインスタンスが存在しません");
        }

        //prefabs = new GameObject[_param.MaxActive];

        if (PoolManager.Instance != null && colurnPrefab != null)
        {
                // スタート時にプレハブを上限分生成しておく
                PoolManager.Instance.Preload(colurnPrefab, _param.MaxActive);
        }

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true) // TODO: ゲーム中のみ実行されるようにする
        {
            float wait = Random.Range(_param.MinInterval, _param.MaxInterval);
            yield return new WaitForSeconds(wait);

            while (activeList.Count >= _param.MaxActive) // すでに上限分アクティブになってる場合は待機
                yield return null;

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

        // スポーン前に初期位置に移動させる
        Vector3 initPos = new Vector3(Random.Range(-1 * _param.InitPosXRange, _param.InitPosXRange), _param.InitPosY, _param.InitPosZ);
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
}
