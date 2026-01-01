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

    // X軸方向の初期最大ずれ角度
    [SerializeField] private float maxAngleX;
    public float MaxAngleX => maxAngleX;

    // Y軸方向の最大ずれ角度
    [SerializeField] private float maxAngleY;
    public float MaxAngleY => maxAngleY;
}
