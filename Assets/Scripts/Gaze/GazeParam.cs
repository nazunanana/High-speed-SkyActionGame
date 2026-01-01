using UnityEngine;

[CreateAssetMenu(fileName = "GazeParam", menuName = "ScriptableObject/Gaze Param")]
public class GazeParam : ScriptableObject
{
    // 注視点とプレイヤーの距離
    [SerializeField] private float distance;
    public float Distance => distance;

    // X軸方向の初期最大ずれ角度
    [SerializeField] private float maxAngleX;
    public float MaxAngleX => maxAngleX;

    // Y軸方向の最大ずれ角度
    [SerializeField] private float maxAngleY;
    public float MaxAngleY => maxAngleY;
}
