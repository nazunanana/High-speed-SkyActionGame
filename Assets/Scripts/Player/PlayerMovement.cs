using UnityEngine;
using DG.Tweening;

// プレイヤーの移動を制御するスクリプト
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    [SerializeField] private ScriptableObject _inputDataProviderSO;
    private IInputDataProvider _inputData => _inputDataProviderSO as IInputDataProvider;
    private PlayerParam _param;
    private Rigidbody _rb;
    private Vector2 _speed; // X座標方向, Y座標方向の現在スピード
    private Vector2 _plPos;
    private Vector2 _lastPos; // 前フレームのスピード
    private Vector2 _delta; // 前フレームと現フレームの差
    //private bool _isLimit; // 移動制限を受けているか

    // 初期化メソッド
    internal void Initialize(Rigidbody rigidbody, PlayerParam playerParam)
    {
        // コンポーネント取得
        _rb = rigidbody;
        _param = playerParam;

        // 変数の初期化
        _plPos = Vector2.zero;
        _lastPos = _plPos;
        _delta = Vector2.zero;
        _speed.x = 0.0f;
        _speed.y = 0.0f;
        //_isLimit = false;
    }

    void FixedUpdate()
    {
        if (!_gameData.IsStart) return;
        float targetSpeed;
        float _maxSpeedX = _param.MaxSpeedX * Mathf.Max(1, _gameData.Speed * 0.5f + 0.5f);
        float _maxSpeedY = _param.MaxSpeedY * Mathf.Max(1, _gameData.Speed * 0.5f + 0.5f);
        // X方向のスピード算出
        if (_inputData.PlMoveX == 0)
        {
            if (Mathf.Abs(_speed.x) <= 0.05f) _speed.x = 0.0f;
            _speed.x = EasingCul.FloatCubicEasing(_speed.x, 0, _param.MovLerpRate);
        }
        else
        {
            targetSpeed = _maxSpeedX * _inputData.PlMoveX;
            _speed.x = EasingCul.FloatCubicEasing(_speed.x, targetSpeed, _param.MovLerpRate);
        }
        // Y方向のスピード算出
        if (_inputData.PlMoveY == 0)
        {
            if (Mathf.Abs(_speed.y) <= 0.05f) _speed.y = 0.0f;
            _speed.y = EasingCul.FloatCubicEasing(_speed.y, 0, _param.MovLerpRate);
        }
        else
        {
            targetSpeed = _maxSpeedY * _inputData.PlMoveY;
            _speed.y = EasingCul.FloatCubicEasing(_speed.y, targetSpeed, _param.MovLerpRate);
        }

        // 移動スピード設定
        Vector3 force = new Vector3(_speed.x, _speed.y, 0.0f);
        // 移動させる
        _rb.linearVelocity = force * Time.fixedDeltaTime;
        // 横の移動制限を超えないようにする
        // float limitRangeX = _gameData.LimitRangeX;
        // if (Mathf.Abs(_rb.position.x) >= limitRangeX)
        // {
        //     _rb.position = new Vector3(Mathf.Clamp(_rb.position.x, -limitRangeX, limitRangeX), _rb.position.y, _rb.position.z);
        //     _isLimit = true;
        // }
        // else
        //     _isLimit = false;

        _plPos = _rb.position;
        _delta = new Vector2(_plPos.x - _lastPos.x, _plPos.y - _lastPos.y);
        _lastPos = _plPos;
    }

    internal void Stop(float fadeTime)
    {
        _rb.linearVelocity = Vector3.zero;
        _speed.x = 0;
        _speed.y = 0;
        Vector3 targetPosition = new Vector3(_rb.position.x, 0, 0);
        _rb.transform.DOMove(targetPosition, fadeTime)
            .SetEase(Ease.Linear)
            .OnComplete(() => _rb.transform.DOKill());
    }

    // Getメソッド
    internal Vector2 GetPlSpeed() => _delta;
    //public bool GetIsLimit() => _isLimit;
}
