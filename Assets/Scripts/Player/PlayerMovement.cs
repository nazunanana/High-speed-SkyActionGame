using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

// プレイヤーの移動スクリプト

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerParam _param;
    private CameraMovement _camera;
    private Rigidbody _rb; // リジットボディコンポーネント
    //private Vector3 plPos; // プレイヤーの位置座標
    private Vector2 _speed; // X座標方向, Y座標方向の現在スピード
    private float _maxSpeedX; // X座標方向の最大スピード(可変)
    private float _rotAngleY;
    //private float _rotAngleX;
    private Vector2 lastPos;
    private Vector2 delta;

    public void Initialize(CameraMovement cameraMovement)
    {
        // コンポーネント取得
        _rb = GetComponent<Rigidbody>();
        _camera = cameraMovement;

        PositionInit();
    }

    void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private void Move()
    {
        float targetSpeed;
        // X方向のスピード算出
        if (InputHandler.Instance.plMoveX == 0)
        {
            if (Mathf.Abs(_speed.x) <= 0.05f) _speed.x = 0.0f;
            _speed.x = EasingCul.FloatCubicEasing(_speed.x, 0, _param.MovLerpRate);
        }
        else
        {
            targetSpeed = _maxSpeedX * InputHandler.Instance.plMoveX;
            _speed.x = EasingCul.FloatCubicEasing(_speed.x, targetSpeed, _param.MovLerpRate);
            //_speed.x = Mathf.Clamp(_speed.x + _param.MovAcceleration, 0, _maxSpeedX);
        }
        // Y方向のスピード算出
        if (InputHandler.Instance.plMoveY == 0)
        {
            if (Mathf.Abs(_speed.y) <= 0.05f) _speed.y = 0.0f;
            _speed.y = EasingCul.FloatCubicEasing(_speed.y, 0, _param.MovLerpRate);
        }
        else
        {
            targetSpeed = _param.MaxSpeedY * InputHandler.Instance.plMoveY;
            _speed.y = EasingCul.FloatCubicEasing(_speed.y, targetSpeed, _param.MovLerpRate);
            //_speed.y = Mathf.Clamp(_speed.y + _param.MovAcceleration, 0, _param.MaxSpeedY);

        }

        // 移動スピード設定
        Vector3 force = new Vector3(_speed.x, _speed.y, 0.0f);
        // 移動させる
        _rb.linearVelocity = force * Time.fixedDeltaTime;

        Vector2 plPos = _rb.position;
        delta = new Vector2(plPos.x - lastPos.x, plPos.y - lastPos.y);
        //Debug.Log("_speedX : " + _speed.x + ", transform : " + plPos.x);
        lastPos = plPos;
    }

    private void Rotate()
    {
        _rb.transform.rotation = Quaternion.Euler(_param.RotAngleX, _camera.GetRotation(), 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("column"))
        {
            Debug.Log("障害物と衝突");
            GameManager.Instance.ChangeSpeed(-0.2f);
        }
    }

    public Vector2 GetPlSpeed()
    {
        return delta;
    }

    public Vector3 GetPosition()
    {
        return _rb.position;
    }

    public Vector3 GetRotation()
    {
        return _rb.transform.eulerAngles;
    }

    public float GetDirection()
    {
        return _param.Direction;
    }

    private void PositionInit()
    {
        _rb.transform.position = Vector3.zero;
        _rb.transform.rotation = Quaternion.Euler(_param.RotAngleX, 0, 0);
        _rb.linearVelocity = Vector3.zero; // いらなかったら消す
        _rb.angularVelocity = Vector3.zero; // いらなかったら消す

        //plPos = _rb.transform.position;
        lastPos = GetPosition();
        delta = Vector2.zero;
        _speed.x = 0.0f;
        _speed.y = 0.0f;
        _maxSpeedX = _param.MaxSpeedX;
        _rotAngleY = 0.0f;
    }
}
