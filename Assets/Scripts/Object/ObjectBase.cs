using UnityEngine;

// 流れてくるオブジェクトの基底クラス

public abstract class ObjectBase : MonoBehaviour, ICollisionEffect
{
    [SerializeField] protected SpawnConfig _config;
    [SerializeField] private ScriptableObject _gameDataProviderSO;
    protected IInGameDataProvider GameData => _gameDataProviderSO as IInGameDataProvider;
    // スポナー
    public SpawnerBase owner;
    // 派生クラスで変更可
    protected virtual Vector3 Speed => new Vector3(0, 0, -_config.InitMaxSpeed * GameData.Speed);
    // 派生クラスで実装
    protected abstract void OnHitPlayer(PlayerManager player);

    void FixedUpdate()
    {
        if (transform.position.z <= _config.ReturnPosZ) { Despawn(); return; }
        transform.Translate(Speed);
    }

    // プレイヤーと接触時に呼び出される
    public void ApplyCollisionEffect(PlayerManager player)
    {
        // 衝突によるプレイヤー効果（派生クラスに処理を記載）
        OnHitPlayer(player);
        Despawn();
    }
    // スポナーのデスポーン処理を発火
    protected void Despawn() => owner?.Despawn(gameObject);
}