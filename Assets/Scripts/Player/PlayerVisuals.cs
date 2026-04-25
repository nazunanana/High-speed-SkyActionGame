using UnityEngine;
using DG.Tweening;

// プレイヤーの見た目変化を制御するスクリプト
public class PlayerVisuals : MonoBehaviour
{
    [SerializeField] private ParticleSystem _speedLine;
    private PlayerManager _manager;
    private Renderer[] _renderers;
    private PlayerParam _param;

    internal void Initialize(Renderer[] renderers, PlayerParam playerParam, PlayerManager manager)
    {
        // コンポーネント取得
        _manager = manager;
        _renderers = renderers;
        _param = playerParam;
        _speedLine.Stop();

        _manager.OnDamage += ApplyDamage;
        _manager.OnSpeedUp += ApplySpeedUp;
    }

    internal void Stop()
    {
        _speedLine.Stop();
    }

    // 指定した秒数だけ色を変更する
    internal void ChangeColor(Color color)
    {
        foreach (var renderer in _renderers)
        {
            foreach (var mat in renderer.materials)
            {
                // 色変え
                mat.SetColor("_Color", color);
                mat.DOColor(Color.white, "_Color", _param.ColorDuration); // 0.4f
            }
        }
    }

    // 指定した秒数だけパーティクル表示
    internal void PlaySpeedLine()
    {
        _speedLine.Play();
        DOVirtual.DelayedCall(_param.SpeedLineDuration, () => _speedLine.Stop());
    }

    // ダメージを受けた時の処理
    private void ApplyDamage()
    {
        ChangeColor(_param.DamageColor);
    }

    // スピードアップする時の処理
    private void ApplySpeedUp()
    {
        ChangeColor(_param.SpeedUpColor);
        PlaySpeedLine();
    }
}
