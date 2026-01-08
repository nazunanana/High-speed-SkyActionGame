using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
using UniVRM10;

// プレイヤーの移動スクリプト

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerParam _param;
    //[SerializeField] private Color defaultColor;
    [SerializeField] private Color speedUpColor;
    [SerializeField] private Color damageColor;
    private CameraMovement _camera;
    private Rigidbody _rb; // リジットボディコンポーネント
    private Renderer[] renderers;
    private Vector2 _speed; // X座標方向, Y座標方向の現在スピード
    private float _maxSpeedX; // X座標方向の最大スピード(可変)
    private Vector2 lastPos;
    private Vector2 delta;
    public bool IsLimit { get; private set; }

    public void Initialize(CameraMovement cameraMovement)
    {
        // コンポーネント取得
        _rb = GetComponent<Rigidbody>();
        _camera = cameraMovement;
        renderers = GetComponentsInChildren<Renderer>();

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
        // 横の移動制限を超えないようにする
        if (Mathf.Abs(_rb.position.x) >= _param.LimitRange)
        {
            _rb.position = new Vector3(Mathf.Clamp(_rb.position.x, -_param.LimitRange, _param.LimitRange), _rb.position.y, _rb.position.z);
            IsLimit = true;
        }
        else
            IsLimit = false;

        Vector2 plPos = _rb.position;
        delta = new Vector2(plPos.x - lastPos.x, plPos.y - lastPos.y);
        //Debug.Log("plPos.x" + plPos.x + ", isWall : " + IsLimit);
        lastPos = plPos;
    }

    private void Rotate()
    {
        _rb.transform.rotation = Quaternion.Euler(_param.RotAngleX, _camera.GetRotation() + _param.DirectionY, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("column"))
        {
            Debug.Log("障害物と衝突");
            ChangeColor(damageColor);
            GameManager.Instance.ChangeSpeed(_param.DecreaseSpeed);
        }
        if (other.gameObject.CompareTag("feather"))
        {
            Debug.Log("羽と衝突");
            ChangeColor(speedUpColor);
            GameManager.Instance.ChangeSpeed(_param.IncreasedSpeed);
        }
    }

    private void ChangeColor(Color color)
    {
        foreach (var renderer in renderers)
        {
            foreach (var mat in renderer.materials)
            {
                // 現在のGlobalColorから指定色へ一瞬で変え、0.4秒で白(元)に戻す
                mat.SetColor("_Color", color);
                mat.DOColor(Color.white, "_Color", 0.4f);
            }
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

    public float GetDirectionX()
    {
        return _param.DirectionX;
    }

    public float GetLimitRange()
    {
        return _param.LimitRange;
    }

    private void PositionInit()
    {
        _rb.transform.position = Vector3.zero;
        _rb.transform.rotation = Quaternion.Euler(_param.RotAngleX, _param.DirectionY, -2);
        _rb.linearVelocity = Vector3.zero; // いらなかったら消す
        _rb.angularVelocity = Vector3.zero; // いらなかったら消す

        lastPos = GetPosition();
        delta = Vector2.zero;
        _speed.x = 0.0f;
        _speed.y = 0.0f;
        _maxSpeedX = _param.MaxSpeedX;
        IsLimit = false;
    }
}
