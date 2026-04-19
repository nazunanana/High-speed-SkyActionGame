using UnityEngine;
using System.Collections;
using System;
using DG.Tweening;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private CameraParam _param;
    private PlayerManager _player;
    private Vector3 plPos;
    private Vector3 plRot;
    private float camAngle;
    private float _speed;
    private float maxSpeed;
    private float diff;
    private float height;
    private float lookUpAngle;
    public void Initialize(PlayerManager playerManager)
    {
        _player = playerManager;
        PositionInit();
    }

    void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private void Move()
    {
        if (_player.GetIsLimit()) // プレイヤーが壁に衝突している時
        {
            _speed = 0;
            return;
        }

        float input = InputHandler.Instance.plMoveX;

        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        float plPosX = plPos.x;

        float maxAngleX = _param.MaxAngleX * Mathf.Max(1, GameManager.Instance.Speed);
        float maxDiff = _param.Distance * Mathf.Tan(maxAngleX * Mathf.Deg2Rad); // MaxAngleXは変動
        float target = plPosX;

        diff = target - transform.position.x;
        float clampedDiff = Mathf.Clamp(Mathf.Abs(diff), 0, maxDiff);
        //float t = EasingCul.EaseInOutSine(clampedDiff / maxDiff);
        float t = clampedDiff / maxDiff;

        if (input == 0 && Mathf.Abs(diff) < 0.001f)
        {
            _speed = 0;
            transform.position = new Vector3(plPosX, height, -1 * _param.Distance);
            return;
        }

        float plSpeedX = _player.GetPlSpeed().x;
        if(plSpeedX * maxSpeed < 0 && Mathf.Abs(diff) < 0.1f) maxSpeed = 0; // プレイヤーが逆方向に進む時
        if (input != 0 && Mathf.Abs(plSpeedX) >= Mathf.Abs(maxSpeed))
        {
            maxSpeed = plSpeedX; // maxSpeed更新
        }

        if (input == 0)
            _speed = Mathf.Lerp(0, maxSpeed * _param.DecelerationRate, t);
        else
            _speed = Mathf.Lerp(0, maxSpeed, t);

        transform.position += new Vector3(_speed, 0, 0);

        // Debug.Log("---------------------------------");
        // Debug.Log("plSpeed : " + plSpeedX + ", maxSpeed : " + maxSpeed);
        // Debug.Log("_speed : " + _speed + ", diff : " + diff + ", maxDiff : " + maxDiff);
    }

    private void Rotate()
    {
        transform.rotation = Quaternion.Euler(camAngle + lookUpAngle, 0, 0f); // GetRotation()/2
    }

    internal void GetAway(float duration, Action onComplete)
    {
        // 目標とする角度（X軸以外は現在の値を維持）
    Vector3 targetRotation = new Vector3(_param.LookUpLimit, transform.eulerAngles.y, transform.eulerAngles.z);

    // 回転させる
    transform.DORotate(targetRotation, duration)
        .SetEase(Ease.Linear)
        .OnComplete(() => 
        {
            transform.DOKill();
            onComplete?.Invoke();
        });
    }

    internal void Overtake(float duration)
    {
        Vector3 targetPosition = new Vector3(transform.position.x, transform.position.y, 1.5f);
        transform.DOMove(targetPosition, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() => transform.DOKill());
    }

    public float GetCamSpeedX()
    {
        return _speed;
    }

    public float GetRotation()
    {
        return Mathf.Atan2(diff, _param.Distance) * Mathf.Rad2Deg * 1.8f;
    }

    private void PositionInit()
    {
        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        //_speed = Vector2.zero;
        camAngle = _param.Angle;
        height = _param.Height + plPos.y;
        Debug.Log(height);
        transform.position = new Vector3(0, height, -1 * _param.Distance);
        _speed = 0;
        maxSpeed = 0;
        diff = 0;
        lookUpAngle = 0;
        //transform.LookAt(_gaze.transform.position);
        transform.rotation = Quaternion.Euler(camAngle, 0f, 0f);
    }
}
