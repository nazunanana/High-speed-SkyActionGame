using Unity.VisualScripting;
using UnityEngine;

public class ColurnMovement : MonoBehaviour
{
    Rigidbody _rb;
    [SerializeField] private ColurnParam _param;
    [System.NonSerialized] public ColurnSpawner ownerSpawner;
    [System.NonSerialized] public GameObject originalPrefab;
    private float _speed;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        //colliders = GetComponentsInChildren<Collider>(includeInactive: true);

        Initialize();
    }

    private void Initialize()
    {
        _speed = _param.InitMaxSpeed;
    }

    public void OnSpawn()
    {
        // 物理をリセット
        _rb.linearVelocity = Vector3.zero;
        _rb.Sleep();
        _rb.isKinematic = false;
    }

    public void OnReturn()
    {
        // 物理を停止して無効化する
        _rb.linearVelocity = Vector3.zero;
        _rb.Sleep();
        _rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        if(transform.position.z <= _param.ReturnPosZ)
        {
            OnReturn();
            ownerSpawner?.Despawn(gameObject);
            return;
        }
        Move();
    }

    private void Move()
    {
        Vector3 force = new Vector3(0, 0, _speed);
        _rb.AddForce(force);
    }

    // 外部（寿命や衝突で）から返却する時に呼ぶ
    // public void ReturnToPool()
    // {
    //     // ownerSpawner に通知して管理リストから除去してもらう（あれば）
    //     ownerSpawner?.NotifyReturned(gameObject);

    //     // Pool に戻す（originalPrefab を指定しているならそれを渡す）
    //     SimplePool.Instance?.Return(gameObject, originalPrefab);
    // }
}
