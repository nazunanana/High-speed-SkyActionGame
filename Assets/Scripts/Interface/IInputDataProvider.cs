using UnityEngine;
using System;

public interface IInputDataProvider
{
    float PlMoveX { get; }
    float PlMoveY { get; }
    bool IsConfirm { get; }
    bool IsBack { get; }
}