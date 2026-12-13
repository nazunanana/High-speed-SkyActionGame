using System;
using UnityEngine;

// プレイヤーの衝突判定を検知するスクリプト
public class PlayerCollision : MonoBehaviour
{
    private PlayerParam _param;
    private PlayerVisuals _visuals;
    private PlayerSE _se;
    private float _noDamageTimer; // 加速時の無敵時間
    public event Action<ICollisionEffect> OnHitObject;
    public event Action<bool> OnWallHit;

    // 初期化メソッド
    internal void Initialize(PlayerParam playerParam)
    {
        // コンポーネント取得
        _param = playerParam;
        _visuals = GetComponent<PlayerVisuals>();
        _se = GetComponent<PlayerSE>();
        _noDamageTimer = 0;
    }

    void Update()
    {
        // 無敵時間中の場合、カウントを減らす
        if (_noDamageTimer > 0)
        {
            _noDamageTimer -= Time.deltaTime;
            if (_noDamageTimer <= 0) _noDamageTimer = 0;
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        // 接触したオブジェクトを取得し、イベント発火
        if (collider.gameObject.TryGetComponent<ICollisionEffect>(out var obj))
        {
            OnHitObject?.Invoke(obj);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 壁に接触中ならtrue
        if (collision.gameObject.CompareTag("SideWall"))
        {
            OnWallHit?.Invoke(true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        // 壁から離れたならfalse
        if (collision.gameObject.CompareTag("SideWall"))
        {
            OnWallHit?.Invoke(false);
        }
    }
}
