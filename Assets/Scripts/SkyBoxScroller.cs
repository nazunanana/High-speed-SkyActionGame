using UnityEngine;

// スカイボックスをZ軸方向に動かす
public class SkyBoxScroller : MonoBehaviour
{
    [SerializeField] private float _scrollSpeed;
    [SerializeField] private CameraMovement _camera;
    private Material skyboxMaterial;
    private float offsetX;
    private float offsetY;

    void Start()
    {
        // 現在のスカイボックスのマテリアルを取得
        skyboxMaterial = RenderSettings.skybox;
        offsetX = 0f;
        offsetY = 0f;
    }

    void Update()
    {
        // オフセット計算
        offsetX += _camera.GetCamSpeedX() * 0.5f;
        offsetY += _scrollSpeed * Time.deltaTime;
        
        // 3. マテリアルの「メインテクスチャ」のオフセットを更新
        skyboxMaterial.SetVector("_cloudOffset", new Vector4(offsetX, offsetY, 0, 0));
        skyboxMaterial.SetVector("_underCloudOffset",  new Vector4(-1 * offsetX, -1 * offsetY, 0, 0));
    }
}
