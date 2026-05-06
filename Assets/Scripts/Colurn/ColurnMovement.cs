using Unity.VisualScripting;
using UnityEngine;

public class ColurnMovement : MonoBehaviour, ICollisionEffect
{
    //Rigidbody _rb;
    [SerializeField] private SpawnConfig _config;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
    [System.NonSerialized] internal SpawnerBase<ColurnMovement> ownerSpawner;
    [System.NonSerialized] internal GameObject originalPrefab;
    private float _speed;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        _speed = _config.InitMaxSpeed;
    }

    void FixedUpdate()
    {
        if (transform.position.z <= _config.ReturnPosZ)
        {
            ownerSpawner?.Despawn(gameObject);
            return;
        }
        _speed = _config.InitMaxSpeed * _gameData.Speed;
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

    public void ApplyCollisionEffect(PlayerManager player)
    {
        player.ApplyDamage();
    }
}
