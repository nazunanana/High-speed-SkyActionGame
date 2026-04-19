using UnityEngine;

public class PlayerRigging : MonoBehaviour
{
    [SerializeField] private Transform[] rigOffsets;
    [SerializeField] private RigOffsetParam _param;

    void Update()
    {
        for (int i = 0; i < rigOffsets.Length; i++)
        {
            rigOffsets[i].localRotation = Quaternion.Euler(_param.Rotation[i]);
        }
    }
}
