using System;
using UnityEngine;

// 各プレイヤースクリプトを管理するスクリプト
public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerParam _param;
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerRotation _rotation;
    [SerializeField] private PlayerVisuals _visuals;
    //[SerializeField] private PlayerCollision _collision;
    private PlayerCollision _collision;
    [SerializeField] private PlayerSE _se;

    public event Action OnDamage;
    public event Action OnSpeedUp;
    public event Action<bool> OnWallHit;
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
        _collision = GetComponentInChildren<PlayerCollision>();
        _movement.Initialize(_rb, _param);
        _rotation.Initialize(_rb, _param, _camera);
        _visuals.Initialize(_renderers, _param, this);
        _collision.Initialize(_param);
        _se.Initialize(this);

        _collision.OnObstacle += HandleObstacle;
        _collision.OnWallHit += HandleWallHit;
    }

    internal void Stop(float fadeTime)
    {
        _movement.Stop(fadeTime);
        _visuals.Stop();
    }

    internal void Disabled()
    {
        _movement.enabled = false;
        _rotation.enabled = false;
        _visuals.enabled = false;
        _collision.enabled = false;
        _se.enabled = false;

        // _collision.OnObstacle -= HandleObstacle;
        // _collision.OnWallHit -= HandleWallHit;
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

    private void HandleObstacle(ObjectType type)
    {
        switch (type)
        {
            case ObjectType.Damage:
                OnDamage?.Invoke();
                break;
            case ObjectType.SpeedUp:
                OnSpeedUp?.Invoke();
                break;
        }
    }

    private void HandleWallHit(ObjectType type, bool isColliding)
    {
        if (type == ObjectType.Wall)
            OnWallHit?.Invoke(isColliding);
    }
}