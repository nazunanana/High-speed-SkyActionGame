using UnityEngine;

// 柱（障害物）スクリプト

public class ColurnMovement : ObjectBase
{
    // プレイヤー接触時にプレイヤーに起こす効果
    protected override void OnHitPlayer(PlayerManager player) => player.ApplyDamage();
}
