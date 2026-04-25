using UnityEngine;

[CreateAssetMenu(fileName = "GameDataProvider", menuName = "ScriptableObject/GameDataProvider")]
public class GameDataProvider : ScriptableObject, IInGameDataProvider
{
    private static GameDataProvider _instance;
    [SerializeField] private float speed;
    [SerializeField] private bool isStart;
    [SerializeField] private float maxSpeed;

    public float Speed => speed;
    public bool IsStart => isStart;
    public float MaxSpeed => maxSpeed;

    internal void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    internal void SetIsStart(bool newIsStart)
    {
        isStart = newIsStart;
    }
}
