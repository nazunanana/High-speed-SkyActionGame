using UnityEngine;
using System;

// public enum ObjectType
// {
//     Damage,
//     SpeedUp
// }

public interface ICollisionEffect
{
    void ApplyCollisionEffect(PlayerManager player);
}