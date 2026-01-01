using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private CameraParam _param;
    [SerializeField] private GazeMovement _gaze;
    private PlayerMovement _player;
    private Vector3 plPos;
    private Vector3 plRot;
    //private Vector2 _speed;
    private float camAngle;
    private Vector2 nextPos;
    private bool isMoveX;
    private bool isMoveY;
    private Vector2 maxSpeed;
    public void Initialize(PlayerMovement playerMovement)
    {
        _player = playerMovement;
        PositionInit();
    }

    void FixedUpdate()
    {
        Vector2 input = new Vector2(InputHandler.Instance.plMoveX, InputHandler.Instance.plMoveY);
        //if(input == Vector2.zero)

        plPos = _player.GetPosition();
        plRot = _player.GetRotation();

        Vector2 maxDiff = new Vector2(_param.Distance * Mathf.Tan(_param.MaxAngleX * Mathf.Deg2Rad), _param.Distance * Mathf.Tan(_param.MaxAngleY * Mathf.Deg2Rad));
        Vector2 target = new Vector2(plPos.x, plPos.y + _param.Height);

        Vector2 diff = new Vector2(Mathf.Abs(transform.position.x - target.x), Mathf.Abs(transform.position.y - target.y));
        Vector2 clampedDiff = new Vector2(Mathf.Clamp(diff.x, 0, maxDiff.x), Mathf.Clamp(diff.y, 0, maxDiff.y));
        Vector2 t = clampedDiff / maxDiff;

        // nextPos.x = Mathf.Lerp(transform.position.x, target.x - (clampedDiff.x * input.x), EasingCul.EaseInOutCubic(t.x));
        // nextPos.y = Mathf.Lerp(transform.position.y, target.y - (clampedDiff.y * input.y), EasingCul.EaseInOutCubic(t.y));

        if (input.x == 0 && isMoveX)
        {
            maxSpeed.x = _player.GetPlMaxSpeed().x;
            isMoveX = false;
        }
        else if (input.x != 0)
        {
            if(!isMoveX) isMoveX = true;
            maxSpeed.x = _player.GetPlMaxSpeed().x;
        }

        if (input.y == 0 && isMoveY)
        {
            maxSpeed.y = _player.GetPlMaxSpeed().y;
            isMoveY = false;
        }
        else if (input.y != 0)
        {
            if(!isMoveY) isMoveY = true;
            maxSpeed.y = _player.GetPlMaxSpeed().y;
        }

        nextPos.x = Mathf.Lerp(0, maxSpeed.x, EasingCul.EaseInOutQuad(t.x));
        nextPos.y = Mathf.Lerp(0, maxSpeed.y, EasingCul.EaseInOutQuad(t.y));

        Debug.Log("------------------------");
        // Debug.Log("diff : " + diff + ", clampedDiff : " + clampedDiff);
        Debug.Log("nextPosX : " + nextPos.x + ", maxSpeedX : " + maxSpeed.x);
        Debug.Log("isMoveX : " + isMoveX + ", isMoveY : " + isMoveY);
        Debug.Log("t : " + t);

        transform.position += new Vector3(nextPos.x, nextPos.y, 0);
    }

    void Update()
    {
        //transform.position = new Vector3(nextPos.x, nextPos.y, transform.position.z);
    }

    void LateUpdate()
    {
        //transform.LookAt(_gaze.transform.position);
    }

    private void PositionInit()
    {
        plPos = _player.GetPosition();
        plRot = _player.GetRotation();
        //_speed = Vector2.zero;
        camAngle = _player.GetDirection() - Quaternion.Euler(plRot).x - 90;
        nextPos = transform.position = plPos + new Vector3(0, _param.Height, -1 * _param.Distance);
        isMoveX = false;
        isMoveY = false;
        maxSpeed = Vector2.zero;
        //transform.LookAt(_gaze.transform.position);
    }
}
