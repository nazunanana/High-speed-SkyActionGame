using UnityEngine;
using DG.Tweening;

public class FeatherBlinker : MonoBehaviour
{
    [SerializeField] private FeatherParam _param;

    void Start()
    {
        // color1からcolor2へ、無限に往復（Yoyo）しながらループ
        GetComponent<Renderer>().material.DOColor(_param.BlinkColor, _param.BlinkDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutQuad); // 滑らかな加減速
    }
}
