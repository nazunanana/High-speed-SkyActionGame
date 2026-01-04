using Unity.VisualScripting;
using UnityEngine;

public class ColurnMovement : MonoBehaviour
{
    //Rigidbody _rb;
    [SerializeField] private ColurnParam _param;
    [System.NonSerialized] public ColurnSpawner ownerSpawner;
    [System.NonSerialized] public GameObject originalPrefab;
    private float _speed;
    //private Collider col;

    void Awake()
    {
        //_rb = GetComponent<Rigidbody>();
        //col = GetComponent<Collider>();

        Initialize();
    }

    private void Initialize()
    {
        _speed = _param.InitMaxSpeed;
    }

    public void OnSpawn()
    {
        // 物理をリセット
        // _rb.linearVelocity = Vector3.zero;
        // _rb.Sleep();
    }

    public void OnReturn()
    {
        // 物理を停止して無効化する
        // _rb.linearVelocity = Vector3.zero;
        // _rb.Sleep();
    }

    void FixedUpdate()
    {
        if (transform.position.z <= _param.ReturnPosZ)
        {
            //OnReturn();
            ownerSpawner?.Despawn(gameObject);
            return;
        }
        _speed = _param.InitMaxSpeed * GameManager.Instance.Speed;
        transform.Translate(0, 0, _speed * -1);
    }

    // 衝突したら即Return
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("プレイヤーと衝突");
            //OnReturn();
            ownerSpawner?.Despawn(gameObject);
        }
    }
}
