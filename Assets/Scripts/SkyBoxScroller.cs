using UnityEngine;

// スカイボックスをZ軸方向に動かす
public class SkyBoxScroller : MonoBehaviour
{
    [SerializeField] private float _scrollSpeedY;
    [SerializeField] private float _scrollSpeedX;
    [SerializeField] private CameraMovement _camera;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    private Material skyboxMaterial;
    private float offsetX;
    private float offsetY;

    void Start()
    {
        // 現在のスカイボックスのマテリアルを取得
        skyboxMaterial = RenderSettings.skybox;
        Initialize();
    }

    internal void Initialize()
    {
        offsetX = 0f;
        offsetY = 0f;
    }

    void Update()
    {
        // オフセット計算
        offsetX += _camera.GetCamSpeedX() * _scrollSpeedX * _gameData.Speed;
        offsetY += _scrollSpeedY * Time.deltaTime * _gameData.Speed;

        // オフセットを更新
        skyboxMaterial.SetVector("_cloudOffset", new Vector4(offsetX, offsetY, 0, 0));
        skyboxMaterial.SetVector("_underCloudOffset", new Vector4(-1 * offsetX, -1 * offsetY, 0, 0));
    }
}
