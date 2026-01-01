using UnityEngine;

[CreateAssetMenu(fileName = "PlayerParam", menuName = "ScriptableObject/Player Stats")]
public class PlayerParam : ScriptableObject
{
    // アバタX軸回転
    [SerializeField] private float rotAngleX;
    public float RotAngleX => rotAngleX;

    // アバタの向き
    [SerializeField] private float direction;
    public float Direction => direction;

    // X軸方向の初期最大スピード
    [SerializeField] private float maxSpeedX;
    public float MaxSpeedX => maxSpeedX;

    // Y軸方向の初期最大スピード
    [SerializeField] private float maxSpeedY;
    public float MaxSpeedY => maxSpeedY;

    // // 移動加速度
    // [SerializeField] private float movAcceleration;
    // public float MovAcceleration => movAcceleration;

    // 移動するときの補間値
    [SerializeField] private float movLerpRate;
    public float MovLerpRate => movLerpRate;

    // 回転するときの補間値
    [SerializeField] private float rotLerpRate;
    public float RotLerpRate => rotLerpRate;

    // Y軸方向の初期最大回転量
    [SerializeField] private float maxRotAngleY;
    public float MaxRotAngleY => maxRotAngleY;
}
