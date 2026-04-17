using Unity.VisualScripting;
using UnityEngine;

public class ColurnMovement : MonoBehaviour, ICollisionEffect
{
    //Rigidbody _rb;
    [SerializeField] private ColurnParam _param;
    [System.NonSerialized] public ColurnSpawner ownerSpawner;
    [System.NonSerialized] public GameObject originalPrefab;
    private float _speed;
    //private Collider col;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        _speed = _param.InitMaxSpeed;
    }

    void FixedUpdate()
    {
        if (transform.position.z <= _param.ReturnPosZ)
        {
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
            ownerSpawner?.Despawn(gameObject);
        }
    }

    // 障害物の種類
    public ObjectType GetObjectType()
    {
        return ObjectType.Damage;
    }
}
