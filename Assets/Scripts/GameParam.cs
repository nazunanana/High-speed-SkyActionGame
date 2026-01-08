using UnityEngine;

[CreateAssetMenu(fileName = "GameParam", menuName = "ScriptableObject/Game Param")]
public class GameParam : ScriptableObject
{
    // スピード
    [SerializeField] private float forwardSpeed;
    public float ForwardSpeed => forwardSpeed;

    // 最大スピード
    [SerializeField] private float maxSpeed;
    public float MaxSpeed => maxSpeed;

    // 最小スピード
    [SerializeField] private float minSpeed;
    public float MinSpeed => minSpeed;
}
