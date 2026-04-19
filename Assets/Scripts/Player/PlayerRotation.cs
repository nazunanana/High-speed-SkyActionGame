using UnityEngine;

// プレイヤーの回転を制御するスクリプト
public class PlayerRotation : MonoBehaviour
{
    private Rigidbody _rb;
    private PlayerParam _param;
    private CameraMovement _camera;

    // 初期化メソッド
    internal void Initialize(Rigidbody rigidbody, PlayerParam playerParam, CameraMovement cameraMovement)
    {
        // コンポーネント取得
        _rb = rigidbody;
        _param = playerParam;
        _camera = cameraMovement;
    }

    void FixedUpdate()
    {
        _rb.transform.rotation = Quaternion.Euler(_param.DirectionX, _camera.GetRotation() + _param.DirectionY, 0f);
    }
}
