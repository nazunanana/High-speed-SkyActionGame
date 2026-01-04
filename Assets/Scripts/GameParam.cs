using UnityEngine;

[CreateAssetMenu(fileName = "GameParam", menuName = "ScriptableObject/Game Param")]
public class GameParam : ScriptableObject
{
    // スピード
    [SerializeField] private float forwardSpeed;
    public float ForwardSpeed => forwardSpeed;
}
