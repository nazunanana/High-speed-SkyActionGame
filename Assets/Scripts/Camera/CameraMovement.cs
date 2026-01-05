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
        float input = InputHandler.Instance.plMoveX;

        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        float plPosX = plPos.x;

        float maxDiff = _param.Distance * Mathf.Tan(_param.MaxAngleX * Mathf.Deg2Rad);
        float target = plPosX;

        diff = transform.position.x - target;
        float clampedDiff = Mathf.Clamp(Mathf.Abs(diff), 0, maxDiff);
        float t = EasingCul.EaseInOutSine(clampedDiff / maxDiff);

        if (input == 0 && Mathf.Abs(diff) < 0.005f)
        {
            _speed = 0;
            transform.position = new Vector3(plPosX, height, -1 * _param.Distance);
            return;
        }

        float plSpeedX = _player.GetPlSpeed().x;
        if (input != 0 && diff * plSpeedX < 0)
        {
            //if (input.x * plSpeed.x < 0) maxSpeed.x = 0;
            maxSpeed = plSpeedX;
        }

        // if (input.y != 0 && diff.y * plSpeed.y < 0)
        // {
        //     //if (input.y * plSpeed.y < 0) maxSpeed.y = 0;
        //     maxSpeed.y = plSpeed.y;
        // }

        _speed = Mathf.Lerp(0, maxSpeed, Mathf.Clamp(t, _param.MinEasingRate, 1));
        //_speed.y = Mathf.Lerp(0, maxSpeed.y, EasingCul.EaseInOutSine(t.y));

        transform.position += new Vector3(_speed, 0, 0);
        transform.rotation = Quaternion.Euler(camAngle, 0, 0f); // GetRotation()/2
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
        return Mathf.Atan2(diff, _param.Distance) * Mathf.Rad2Deg / 4;
    }

    private void PositionInit()
    {
        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        //_speed = Vector2.zero;
        camAngle = _player.GetDirection() + (Mathf.Repeat(plRot.x + 180, 360) - 180) - 90;
        height = _param.Height + plPos.y;
        transform.position = new Vector3(plPos.x, height, -1 * _param.Distance);
        _speed = 0;
        maxSpeed = 0;
        diff = 0;
        //transform.LookAt(_gaze.transform.position);
        transform.rotation = Quaternion.Euler(camAngle, 0f, 0f);
    }
}
