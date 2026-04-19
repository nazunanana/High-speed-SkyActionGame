using UnityEngine;

[CreateAssetMenu(fileName = "CameraParam", menuName = "ScriptableObject/Camera Param")]
public class CameraParam : ScriptableObject
{
    // カメラとプレイヤーのZ座標距離
    [SerializeField] private float distance;
    public float Distance => distance;

    // カメラ高さ
    [SerializeField] private float height;
    public float Height => height;

    // カメラ角度
    [SerializeField] private float angle;
    public float Angle => angle;

    // X軸方向の初期最大ずれ角度
    [SerializeField] private float maxAngleX;
    public float MaxAngleX => maxAngleX;

    // イージングの最小割合
    [SerializeField] private float decelerationRate;
    public float DecelerationRate => decelerationRate;

    // クリア時のカメラ回転の制限
    [SerializeField] private float lookUpLimit;
    public float LookUpLimit => lookUpLimit;
}
