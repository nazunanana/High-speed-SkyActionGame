using UnityEngine;

[CreateAssetMenu(fileName = "InputDataProvider", menuName = "ScriptableObject/InputDataProvider")]
public class InputDataProvider : ScriptableObject, IInputDataProvider
{
    [SerializeField] private float moveInputX;
    [SerializeField] private float moveInputY;
    [SerializeField] private bool isConfirm;
    [SerializeField] private bool isBack;

    public float PlMoveX => moveInputX;
    public float PlMoveY => moveInputY;
    public bool IsConfirm => isConfirm;
    public bool IsBack => isBack;
    internal void SetMoveInput(Vector2 newMoveInput)
    {
        moveInputX = newMoveInput.x;
        moveInputY = newMoveInput.y;
    }

    internal void SetIsConfirm(bool newIsConfirm)
    {
        isConfirm = newIsConfirm;
    }

    internal void SetIsBack(bool newIsBack)
    {
        isBack = newIsBack;
    }   
}
