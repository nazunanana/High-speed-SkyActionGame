using UnityEngine;

[CreateAssetMenu(fileName = "PlayerParam", menuName = "ScriptableObject/Player Stats")]
public class PlayerParam : ScriptableObject
{
    // アバタX軸回転
    [SerializeField] private float rotAngleX;
    public float RotAngleX => rotAngleX;

    // アバタのY向き
    [SerializeField] private float directionY;
    public float DirectionY => directionY;

    // アバタのX向き
    [SerializeField] private float directionX;
    public float DirectionX => directionX;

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

    // 水平方向の移動制限範囲
    [SerializeField] private float limitRange;
    public float LimitRange => limitRange;

    // 上昇速度
    [SerializeField] private float increasedSpeed;
    public float IncreasedSpeed => increasedSpeed;

    // 減少速度
    [SerializeField] private float decreaseSpeed;
    public float DecreaseSpeed => decreaseSpeed;

    // パーティクル持続時間
    [SerializeField] private float particleDuration;
    public float ParticleDuration => particleDuration;
}
