using UnityEngine;

// 羽アイテムスクリプト
public class FeatherMovement : ObjectBase
{
    // 移動スピード
    protected override Vector3 Speed => new Vector3(0, 0, -_config.InitMaxSpeed * Mathf.Max(0.8f, GameData.Speed));    // プレイヤー接触時にプレイヤーに起こす効果
    protected override void OnHitPlayer(PlayerManager player) => player.ApplySpeedUp();
}
