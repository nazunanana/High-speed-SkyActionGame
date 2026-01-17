using System;
using UnityEngine;

[CreateAssetMenu(fileName = "TextGradientPreset", menuName = "ScriptableObject/TextGradientPreset")]
public class TextGradientPreset : ScriptableObject
{
    [Header("Color Settings")]
    public String Rank;

    [Header("Color Settings")]
    public Color ColorTop;
    public Color ColorBottom;

    [Header("Position Settings")]
    public Vector2 PositionOffset;
}
