using UnityEngine;

[CreateAssetMenu(fileName = "FeatherParam", menuName = "ScriptableObject/Feather Param")]
public class FeatherParam : ScriptableObject
{
    // Z軸方向の初期位置
    [SerializeField] private float initPosZ;
    public float InitPosZ => initPosZ;

    // X軸方向の初期位置の範囲
    [SerializeField] private float initPosXRange;
    public float InitPosXRange => initPosXRange;

    // Y軸方向の初期位置の最低値
    [SerializeField] private float minInitPosY;
    public float MinInitPosY => minInitPosY;

    // Y軸方向の初期位置の最高値
    [SerializeField] private float maxInitPosY;
    public float MaxInitPosY => maxInitPosY;

    // X軸方向の初期位置の除外範囲
    [SerializeField] private float exceptionRange;
    public float ExceptionRange => exceptionRange;

    // 初期最大スピード
    [SerializeField] private float initMaxSpeed;
    public float InitMaxSpeed => initMaxSpeed;

    // リターン時のZ軸方向位置
    [SerializeField] private float returnPosZ;
    public float ReturnPosZ => returnPosZ;

    // 出現最短時間
    [SerializeField] private float minInterval;
    public float MinInterval => minInterval;

    // 出現最長時間
    [SerializeField] private float maxInterval;
    public float MaxInterval => maxInterval;

    // 最大出現個数
    [SerializeField] private int maxActive;
    public int MaxActive => maxActive;

    // 点滅カラー
    [SerializeField] private Color blinkColor;
    public Color BlinkColor => blinkColor;

    // 点滅間隔
    [SerializeField] private float blinkDuration;
    public float BlinkDuration => blinkDuration;
}
