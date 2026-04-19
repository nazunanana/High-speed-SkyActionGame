using UnityEngine;
using System;

public enum ObjectType
{
    Damage,
    SpeedUp,
    Wall
}

public interface ICollisionEffect
{
    ObjectType GetObjectType();
}