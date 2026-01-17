using UnityEngine;

// プレイヤーの衝突判定を検知するスクリプト
public class PlayerCollision : MonoBehaviour
{
    private PlayerParam _param;
    private PlayerVisuals _visuals;

    // 初期化メソッド
    internal void Initialize(PlayerParam playerParam)
    {
        // コンポーネント取得
        _param = playerParam;
        _visuals = GetComponent<PlayerVisuals>();
    }

    // 衝突検知
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("column")) // 衝突したのが柱の場合
        {
            _visuals.ChangeColor(_param.DamageColor);
            GameManager.Instance.ChangeSpeed(_param.DecreaseSpeed);
            GameManager.Instance.ui.Damage();
        }
        if (other.gameObject.CompareTag("feather")) // 衝突したのが羽の場合
        {
            _visuals.PlaySpeedLine();
            _visuals.ChangeColor(_param.SpeedUpColor);
            GameManager.Instance.ChangeSpeed(_param.IncreasedSpeed);
            GameManager.Instance.ui.SpeedUp();
        }
    }
}
