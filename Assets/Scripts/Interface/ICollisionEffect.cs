using UnityEngine;
using System;

// プレイヤーと接触時に効果を発動するオブジェクトのインターフェース

public interface ICollisionEffect
{
    // 接触時にプレイヤーに効果を発動する
    void ApplyCollisionEffect(PlayerManager player);
}