// using UnityEngine;


// public class GazeMovement : MonoBehaviour
// {
//     [SerializeField] private GazeParam _param;
//     private PlayerMovement _player;
//     private Vector3 plPos;
//     private Vector3 plRot;
//     private Vector2 _speed;
//     public void Initialize(PlayerMovement playerMovement)
//     {
//         _player = playerMovement;
//         PositionInit();
//     }

//     void FixedUpdate()
//     {
//         plPos = _player.GetPosition();
//         plRot = _player.GetRotation();

//         Vector2 maxDiff = new Vector2(_param.Distance * Mathf.Tan(_param.MaxAngleX * Mathf.Deg2Rad), _param.Distance * Mathf.Tan(_param.MaxAngleY * Mathf.Deg2Rad));
//         Vector2 target = new Vector2(plPos.x, plPos.y);

//         Vector2 diff = new Vector2(Mathf.Abs(transform.position.x - target.x), Mathf.Abs(transform.position.y - target.y));
//         //if(diff.x <= 0.05f && diff.y <= 0.05f) return;
//         //_speed = diff / maxDiff * _player.GetPlMaxSpeed();

//     }
//     void Update()
//     {
//         transform.position = this.transform.position + new Vector3(_speed.x, _speed.y, 0);
//     }

//     private void PositionInit()
//     {
//         plPos = _player.GetPosition();
//         plRot = _player.GetRotation();
//         _speed = Vector2.zero;
//         transform.position = plPos + Quaternion.Euler(_player.GetDirection(), 0, 0) * Quaternion.Euler(plRot) * new Vector3(0, 0, _param.Distance);
//     }
// }
