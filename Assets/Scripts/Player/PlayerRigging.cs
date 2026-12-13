using UnityEngine;

public class PlayerRigging : MonoBehaviour
{
    [SerializeField] private Transform[] _rigOffsets;
    [SerializeField] private RigOffsetParam _param;

    void Update()
    {
        for (int i = 0; i < _rigOffsets.Length; i++)
        {
            _rigOffsets[i].localRotation = Quaternion.Euler(_param.Rotation[i]);
        }
    }
}
