using UnityEngine;

// 各プレイヤースクリプトを管理するスクリプト
public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerParam _param;
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerRotation _rotation;
    [SerializeField] private PlayerVisuals _visuals;
    [SerializeField] private PlayerCollision _collision;
    [SerializeField] private PlayerSE _se;
    private CameraMovement _camera;
    private Rigidbody _rb;
    private Renderer[] _renderers;

    // 初期化メソッド
    internal void Initialize(CameraMovement cameraMovement)
    {
        // コンポーネント取得
        _rb = GetComponent<Rigidbody>();
        _camera = cameraMovement;
        _renderers = GetComponentsInChildren<Renderer>();

        // Rigidbody初期化
        _rb.transform.position = Vector3.zero;
        _rb.transform.rotation = Quaternion.Euler(_param.DirectionX, _param.DirectionY, -2);
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        // 各プレイヤースクリプト初期化
        _movement.Initialize(_rb, _param);
        _rotation.Initialize(_rb, _param, _camera);
        _visuals.Initialize(_renderers, _param);
        _collision.Initialize(_param);
        _se.Initialize();
    }

    internal void Disabled()
    {
        _movement.enabled = false;
        _rotation.enabled = false;
        _visuals.enabled = false;
        _collision.enabled = false;
        _se.enabled = false;
    }

    internal void Enabled()
    {
        _movement.enabled = true;
        _rotation.enabled = true;
        _visuals.enabled = true;
        _collision.enabled = true;
        _se.enabled = true;
    }

    // Getメソッド
    public Vector3 GetPosition() => _rb.position;
    public Vector3 GetRotation() => _rb.transform.eulerAngles;
    public Vector2 GetPlSpeed() => _movement.GetPlSpeed();
    public bool GetIsLimit() => _movement.GetIsLimit();
}