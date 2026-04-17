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

    // X方向の移動範囲
    [SerializeField] private float limitRangeX;
    public float LimitRangeX => limitRangeX;

    // 制限時間
    [SerializeField] private float limitTime;
    public float LimitTime => limitTime;

    // 基準速度
    [SerializeField] private float basisSpeed;
    public float BasisSpeed => basisSpeed;

    // 上昇速度
    [SerializeField] private float increasedSpeed;
    public float IncreasedSpeed => increasedSpeed;

    // 減少速度
    [SerializeField] private float decreaseSpeed;
    public float DecreaseSpeed => decreaseSpeed;

    // 初期速度割合
    [SerializeField] private float firstSpeedRate;
    public float FirstSpeedRate => firstSpeedRate;

    // 最終速度割合
    [SerializeField] private float endSpeedRate;
    public float EndSpeedRate => endSpeedRate;

    // フェード時間
    [SerializeField] private float fadeTime;
    public float FadeTime => fadeTime;

    // 最大スコア
    [SerializeField] private float maxScore;
    public float MaxScore => maxScore;
}
