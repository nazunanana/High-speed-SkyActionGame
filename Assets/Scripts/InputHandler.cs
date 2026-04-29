using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour, IInputSetting
{
    public static InputHandler Instance { get; private set; }

    [SerializeField] private InputDataProvider _inputData;
    private InputSystem _input;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Initialize();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Initialize()
    {
        _input = new InputSystem();

        // Moveインプット
        _input.Player.Move.performed += OnMove;
        _input.Player.Move.canceled += OnMove;
        // Confirmインプット
        _input.UI.Confirm.started += ctx => _inputData.SetIsConfirm(true);
        // Backインプット
        _input.UI.Back.started += ctx => _inputData.SetIsBack(true);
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
        _inputData.SetMoveInput(context.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        _inputData.SetIsConfirm(false);
        _inputData.SetIsBack(false);
    }
}
