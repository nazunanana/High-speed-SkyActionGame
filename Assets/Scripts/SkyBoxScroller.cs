using UnityEngine;

// スカイボックスをZ軸方向に動かす
public class SkyBoxScroller : MonoBehaviour
{
    [SerializeField] private float _scrollSpeed;
    private Material skyboxMaterial;
    private float currentOffset;

    void Start()
    {
        // 現在のスカイボックスのマテリアルを取得
        skyboxMaterial = RenderSettings.skybox;
        currentOffset = 0f;
    }

    void Update()
    {
        // 時間経過に合わせてオフセット値を計算
        currentOffset += _scrollSpeed * Time.deltaTime;

        Debug.Log(currentOffset);

        // 3. マテリアルの「メインテクスチャ」のオフセットを更新
        skyboxMaterial.SetVector("_cloudOffset", new Vector4(0, currentOffset, 0, 0));
        skyboxMaterial.SetVector("_underCloudOffset",  new Vector4(0, -1 * currentOffset, 0, 0));
    }
}
