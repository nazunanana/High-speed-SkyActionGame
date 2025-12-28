using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance { get; private set; }
    private InputSystem _input;
    private Vector2 _moveInput;
    public float plMoveX => _moveInput.x;
    public float plMoveY => _moveInput.y;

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

    public void SetInGameInput()
    {
        Disable();
        EnablePlayerInput
        (
            _input.Player.Move
        );
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }
}
