using UnityEngine;
using DG.Tweening;

public class FeatherBlinker : MonoBehaviour
{
    [SerializeField] private FeatherParam _param;
    [SerializeField] private GameObject frame_in;
    [SerializeField] private GameObject frame_out;
    private MeshRenderer[] _renderers = new MeshRenderer[2];

    void Start()
    {
        _renderers[0] = frame_in.GetComponent<MeshRenderer>();
        _renderers[1] = frame_out.GetComponent<MeshRenderer>();

        // GetComponent<Renderer>().material.DOColor(_param.BlinkColor, _param.BlinkDuration)
        //     .SetLoops(-1, LoopType.Yoyo)
        //     .SetEase(Ease.InOutQuad); // 滑らかな加減速
        
        foreach (var renderer in _renderers)
        {
            if (renderer == null) continue;
            // 無限ループ
            renderer.material.DOFade(0f, "_BaseColor", _param.BlinkDuration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutQuad); // 滑らかな点滅にする
        }
    }
}
