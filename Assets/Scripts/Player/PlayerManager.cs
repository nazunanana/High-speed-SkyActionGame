using System;
using UnityEngine;

// 各プレイヤースクリプトを管理するスクリプト
public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerParam _param;
    [SerializeField] private PlayerMovement _movement; // 移動
    [SerializeField] private PlayerRotation _rotation; // 回転
    [SerializeField] private PlayerVisuals _visuals; // エフェクト
    private PlayerCollision _collision; // コライダー（子オブジェクトから取得）
    [SerializeField] private PlayerSE _se;

    public event Action OnDamage;
    public event Action OnSpeedUp;
    public event Action<bool> OnWallHit;
    private CameraMovement _camera;
    private Rigidbody _rb;
    private Renderer[] _renderers;

    // 初期化メソッド
    public void Initialize(CameraMovement cameraMovement)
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
    }

    // 終了条件を満たしたときに動きを停止
    public void Stop(float fadeTime)
    {
        _movement.Stop(fadeTime);
        _visuals.Stop();
    }

    public void Disabled()
    {
        _collision.OnHitObject -= HandleHitObject;
        _collision.OnWallHit -= HandleWallHit;

        _movement.enabled = false;
        _rotation.enabled = false;
        _visuals.enabled = false;
        _collision.enabled = false;
        _se.enabled = false;
    }

    public void Enabled()
    {
        _collision.OnHitObject -= HandleHitObject;
        _collision.OnWallHit -= HandleWallHit;
        _collision.OnHitObject += HandleHitObject;
        _collision.OnWallHit += HandleWallHit;

        _movement.enabled = true;
        _rotation.enabled = true;
        _visuals.enabled = true;
        _collision.enabled = true;
        _se.enabled = true;
    }

    // Getメソッド
    public Vector3 GetPosition() => _rb.position;
    public Vector2 GetPlSpeed() => _movement.GetPlSpeed();

    private void HandleHitObject(ICollisionEffect effect)
    {
        effect.ApplyCollisionEffect(this);
    }

    public void ApplyDamage() => OnDamage?.Invoke();
    public void ApplySpeedUp() => OnSpeedUp?.Invoke();

    public void HandleWallHit(bool isColliding)
    {
        OnWallHit?.Invoke(isColliding);
    }
}