using UnityEngine;

[CreateAssetMenu(fileName = "PlayerParam", menuName = "ScriptableObject/Player Stats")]
public class PlayerParam : ScriptableObject
{
    // アバタX軸回転
    [SerializeField] private float directionX;
    public float DirectionX => directionX;

    // アバタのY向き
    [SerializeField] private float directionY;
    public float DirectionY => directionY;

    // X軸方向の初期最大スピード
    [SerializeField] private float maxSpeedX;
    public float MaxSpeedX => maxSpeedX;

    // Y軸方向の初期最大スピード
    [SerializeField] private float maxSpeedY;
    public float MaxSpeedY => maxSpeedY;

    // 移動するときの補間値
    [SerializeField] private float movLerpRate;
    public float MovLerpRate => movLerpRate;

    // 回転するときの補間値
    [SerializeField] private float rotLerpRate;
    public float RotLerpRate => rotLerpRate;

    // Y軸方向の初期最大回転量
    [SerializeField] private float maxRotAngleY;
    public float MaxRotAngleY => maxRotAngleY;

    // 上昇速度
    [SerializeField] private float increasedSpeed;
    public float IncreasedSpeed => increasedSpeed;

    // 減少速度
    [SerializeField] private float decreaseSpeed;
    public float DecreaseSpeed => decreaseSpeed;

    // 色変更持続時間
    [SerializeField] private float colorDuration;
    public float ColorDuration => colorDuration;

    // パーティクル持続時間
    [SerializeField] private float speedLineDuration;
    public float SpeedLineDuration => speedLineDuration;

    // 被ダメ時の色
    [SerializeField] private Color damageColor;
    public Color DamageColor => damageColor;

    // スピードアップ時の色
    [SerializeField] private Color speedUpColor;
    public Color SpeedUpColor => speedUpColor;
}
