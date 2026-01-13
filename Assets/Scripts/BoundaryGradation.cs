using UnityEngine;
using UnityEngine.UI;

public class BoundaryGradation : MonoBehaviour
{
    [SerializeField] private float gradRange;
    [SerializeField] private Image leftImg;
    [SerializeField] private Image rightImg;
    private PlayerManager _player;
    private float limit;
    private float threshold;

    void Start()
    {
        var playerObj = GameObject.FindWithTag("Player");
        if (playerObj == null)
        {
            Debug.LogError("プレイヤーオブジェクトが見当たりません。");
            return;
        }
        _player = playerObj.GetComponent<PlayerManager>();

        leftImg.enabled = true;
        rightImg.enabled = true;
        limit = GameManager.Instance._param.LimitRangeX;
        threshold = limit - gradRange;

        // Volume volume = this.GetComponent<Volume>();
        // if (volume.profile.TryGet(out vig) && volume.profile.TryGet(out blo))
        // {
        //     if (vig == null)
        //     {
        //         Debug.LogError("vignetteが見当たりません。");
        //         return;
        //     }
        //     if (blo == null)
        //     {
        //         Debug.LogError("bloomが見当たりません。");
        //         return;
        //     }
        //     // 初期状態はオフに近い値にしておく
        //     vig.intensity.overrideState = true;
        //     blo.intensity.overrideState = true;
        // }
        // limit = 15;
        // threshold = 12;
    }

    void Update()
    {
        float plPosX = _player.GetPosition().x; // 左右両対応のため絶対値

        // 右側白ぼかし
        if (plPosX > threshold)
        {
            // thresholdとlimit間のどのあたりにいるかでalphaの値を決める
            float alpha = Mathf.Clamp01((plPosX - threshold) / (limit - threshold));
            SetAlpha(rightImg, alpha);
        }
        else
        {
            SetAlpha(rightImg, 0);
        }

        // 左側ぼかし
        if (plPosX < -threshold)
        {
            float alpha = Mathf.Clamp01((-plPosX - threshold) / (limit - threshold));
            SetAlpha(leftImg, alpha);
        }
        else
        {
            SetAlpha(leftImg, 0);
        }
    }

        private void SetAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }
}
