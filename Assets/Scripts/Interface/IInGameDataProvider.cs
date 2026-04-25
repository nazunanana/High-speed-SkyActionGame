using UnityEngine;
using System;

public interface IInGameDataProvider
{
    float Speed { get; }
    bool IsStart { get; }
    float MaxSpeed { get; }
}