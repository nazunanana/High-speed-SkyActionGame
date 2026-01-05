using UnityEngine;

[CreateAssetMenu(fileName = "RigOffsetParam", menuName = "ScriptableObject/RigOffset Param")]
public class RigOffsetParam : ScriptableObject
{
    // リギングのオフセット
    [SerializeField] private Vector3[] rotation;
    public Vector3[] Rotation => rotation;
}
