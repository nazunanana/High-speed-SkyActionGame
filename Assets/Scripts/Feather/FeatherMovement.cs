using UnityEngine;

public class FeatherMovement : MonoBehaviour, ICollisionEffect
{
    [SerializeField] private SpawnConfig _config;
    [System.NonSerialized] internal SpawnerBase<FeatherMovement> ownerSpawner;
    [System.NonSerialized] internal GameObject originalPrefab;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    private IInGameDataProvider _gameData => _gameDataProviderSO as IInGameDataProvider;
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
        _speed = _config.InitMaxSpeed * Mathf.Max(0.8f, _gameData.Speed);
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
        player.ApplySpeedUp();
    }
}
