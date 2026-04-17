using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour, IInputDataProvider
{
    public static InputHandler Instance { get; private set; }
    private InputSystem _input;
    private Vector2 _moveInput;
    public float plMoveX => _moveInput.x;
    public float plMoveY => _moveInput.y;
    public bool IsConfirm { get; private set; }
    public bool IsBack { get; private set; }

    void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        _input = new InputSystem();

        // Moveインプット
        _input.Player.Move.performed += OnMove;
        _input.Player.Move.canceled += OnMove;
        // Confirmインプット
        _input.UI.Confirm.started += ctx => IsConfirm = true;
        // Backインプット
        _input.UI.Back.started += ctx => IsBack = true;
    }

    private void Disable()
    {
        _input.Player.Disable();
    }

    public void Dispose()
    {
        // Moveインプット
        _input.Player.Move.performed -= OnMove;
        _input.Player.Move.canceled -= OnMove;
    }

    // 特定のアクションを有効にする
    private void EnablePlayerInput(params InputAction[] actions)
    {
        _input.Player.Disable();
        foreach (var action in actions) action.Enable();
    }

    private void EnableUIInput(params InputAction[] actions)
    {
        _input.UI.Disable();
        foreach (var action in actions) action.Enable();
    }

    public void SetInGameInput()
    {
        Disable();
        EnablePlayerInput
        (
            _input.Player.Move
        );
    }

    public void SetSelectInput()
    {
        Disable();
        EnableUIInput
        (
            _input.UI.Confirm,
            _input.UI.Back
        );
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        IsConfirm = false;
        IsBack = false;
    }
}
