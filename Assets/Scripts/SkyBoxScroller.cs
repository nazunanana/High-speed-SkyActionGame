using UnityEngine;

// スカイボックスをZ軸方向に動かす
public class SkyBoxScroller : MonoBehaviour
{
    [SerializeField] private float _scrollSpeedY;
    [SerializeField] private float _scrollSpeedX;
    [SerializeField] private CameraMovement _camera;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    private Material _skyboxMaterial;
    private float _offsetX;
    private float _offsetY;

    void Start()
    {
        // 現在のスカイボックスのマテリアルを取得
        _skyboxMaterial = RenderSettings.skybox;
        Initialize();
    }

    internal void Initialize()
    {
        _offsetX = 0f;
        _offsetY = 0f;
    }

    void Update()
    {
        // オフセット計算
        _offsetX += _camera.GetCamSpeedX() * _scrollSpeedX * _gameData.Speed;
        _offsetY += _scrollSpeedY * Time.deltaTime * _gameData.Speed;

        // オフセットを更新
        _skyboxMaterial.SetVector("_cloudOffset", new Vector4(_offsetX, _offsetY, 0, 0));
        _skyboxMaterial.SetVector("_underCloudOffset", new Vector4(-1 * _offsetX, -1 * _offsetY, 0, 0));
    }
}
