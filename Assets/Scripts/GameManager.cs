using UnityEngine;

// ゲームシーン全体のマネージャー
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] public GameParam _param;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private CameraMovement _camera;
    //public GazeMovement _gaze;
    private PlayerManager _player;
    public float Speed { get; private set; } // 前進スピード

    public void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        // インスタンス生成
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        // プレイヤーオブジェクトの生成
        var isExistObj = GameObject.FindWithTag("Player");
        if (isExistObj != null) // 既に存在する場合は削除して生成しなおす
            Destroy(gameObject);

        // コンポーネントの初期化
        _player = Instantiate(playerObj).GetComponent<PlayerManager>();
        _player.Initialize(_camera);
        //_gaze.Initialize(_player);
        _camera.Initialize(_player);

        Speed = _param.ForwardSpeed;

        // inputの初期化
        // InputHandler.Instance.Initialize();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        InputHandler.Instance.SetInGameInput();
    }

    // 前進スピード変更
    public void ChangeSpeed(float amount)
    {
        if (amount < 0 && Speed > _param.MinSpeed || amount > 0 && !IsMaxSpeed())
            Speed += amount;
            Speed = Mathf.Min(_param.MaxSpeed, Speed);
    }

    public bool IsMaxSpeed()
    {
        return Speed >= _param.MaxSpeed;
    }
}
