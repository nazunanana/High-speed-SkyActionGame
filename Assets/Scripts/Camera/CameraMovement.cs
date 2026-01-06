using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private CameraParam _param;
    private PlayerMovement _player;
    private Vector3 plPos;
    private Vector3 plRot;
    private float camAngle;
    private float _speed;
    private float maxSpeed;
    private float diff;
    private float height;
    public void Initialize(PlayerMovement playerMovement)
    {
        _player = playerMovement;
        PositionInit();
    }

    void FixedUpdate()
    {
        if (_player.IsLimit) // プレイヤーが壁に衝突している時
        {
            _speed = 0;
            return;
        }

        float input = InputHandler.Instance.plMoveX;

        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        float plPosX = plPos.x;

        float maxDiff = _param.Distance * Mathf.Tan(_param.MaxAngleX * Mathf.Deg2Rad); // MaxAngleXは変動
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
        if(plSpeedX * maxSpeed < 0) maxSpeed = 0; // プレイヤーが逆方向に進む時
        if (input != 0 && Mathf.Abs(plSpeedX) >= Mathf.Abs(maxSpeed))
        {
            maxSpeed = plSpeedX; // maxSpeed更新
        }

        if (input == 0)
            _speed = Mathf.Lerp(0, maxSpeed * _param.DecelerationRate, t);
        else
            _speed = Mathf.Lerp(0, maxSpeed, t);
        //_speed.y = Mathf.Lerp(0, maxSpeed.y, EasingCul.EaseInOutSine(t.y));

        transform.position += new Vector3(_speed, 0, 0);
        transform.rotation = Quaternion.Euler(camAngle, 0, 0f); // GetRotation()/2

        // Debug.Log("diff : " + diff + ", maxDiff : " + maxDiff);
        // Debug.Log("t : " + t + ", maxSpeed : " + maxSpeed + ", _speed : " + _speed);
    }

    void LateUpdate()
    {
        //transform.LookAt(_gaze.transform.position);
    }

    public float GetCamSpeedX()
    {
        return _speed;
    }

    public float GetRotation()
    {
        Debug.Log(Mathf.Atan2(diff, _param.Distance) * Mathf.Rad2Deg);
        return Mathf.Atan2(diff, _param.Distance) * Mathf.Rad2Deg;
    }

    private void PositionInit()
    {
        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        //_speed = Vector2.zero;
        camAngle = _player.GetDirectionX() + (Mathf.Repeat(plRot.x + 180, 360) - 180) - 90;
        height = _param.Height + plPos.y;
        transform.position = new Vector3(plPos.x, height, -1 * _param.Distance);
        _speed = 0;
        maxSpeed = 0;
        diff = 0;
        //transform.LookAt(_gaze.transform.position);
        transform.rotation = Quaternion.Euler(camAngle, 0f, 0f);
    }
}
