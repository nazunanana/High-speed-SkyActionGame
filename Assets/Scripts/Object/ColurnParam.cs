using UnityEngine;

[CreateAssetMenu(fileName = "ColurnParam", menuName = "ScriptableObject/ColurnParam")]
public class ColurnParam : ScriptableObject
{
    // Z軸方向の初期位置
    [SerializeField] private float initPosZ;
    public float InitPosZ => initPosZ;

    // Y軸方向の初期位置
    [SerializeField] private float initPosY;
    public float InitPosY => initPosY;

    // X軸方向の初期位置の範囲
    [SerializeField] private float initPosXRange;
    public float InitPosXRange => initPosXRange;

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
}
