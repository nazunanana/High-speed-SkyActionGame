using System;
using UnityEngine;

// プレイヤーの衝突判定を検知するスクリプト
public class PlayerCollision : MonoBehaviour
{
    private PlayerParam _param;
    private PlayerVisuals _visuals;
    private PlayerSE _se;
    private float noDamageTimer; // 加速時の無敵時間
    public event Action<ObjectType> OnObstacle;
    public event Action<ObjectType, bool> OnWallHit;

    // 初期化メソッド
    internal void Initialize(PlayerParam playerParam)
    {
        // コンポーネント取得
        _param = playerParam;
        _visuals = GetComponent<PlayerVisuals>();
        _se = GetComponent<PlayerSE>();
        noDamageTimer = 0;
    }

    void Update()
    {
        if (noDamageTimer > 0)
        {
            noDamageTimer -= Time.deltaTime;
            if (noDamageTimer <= 0) noDamageTimer = 0;
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<ICollisionEffect>(out var obj))
        {
            OnObstacle?.Invoke(obj.GetObjectType());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("SideWall"))
        {
            OnWallHit?.Invoke(ObjectType.Wall, true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("SideWall"))
        {
            OnWallHit?.Invoke(ObjectType.Wall, false);
        }
    }
}
