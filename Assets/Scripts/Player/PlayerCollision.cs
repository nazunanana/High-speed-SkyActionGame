using TMPro;
using UnityEngine;

// プレイヤーの衝突判定を検知するスクリプト
public class PlayerCollision : MonoBehaviour
{
    private PlayerParam _param;
    private PlayerVisuals _visuals;
    private PlayerSE _se;
    private float noDamageTimer;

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
        if(noDamageTimer > 0)
        {
            noDamageTimer -= Time.deltaTime;
            if(noDamageTimer <= 0) noDamageTimer = 0;
        }
    }

    // 衝突検知
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("column") && noDamageTimer <= 0) // 衝突したのが柱の場合
        {
            _se.ColurnSE();
            _visuals.ChangeColor(_param.DamageColor);
            GameManager.Instance.ChangeSpeed(_param.DecreaseSpeed);
            GameManager.Instance.ui.Damage();
        }
        if (other.gameObject.CompareTag("feather")) // 衝突したのが羽の場合
        {
            noDamageTimer = 0.3f;
            _se.FeatherSE();
            _se.SpeedUpSE();
            _visuals.PlaySpeedLine();
            _visuals.ChangeColor(_param.SpeedUpColor);
            GameManager.Instance.ChangeSpeed(_param.IncreasedSpeed);
            GameManager.Instance.ui.SpeedUp();
        }
    }
}
