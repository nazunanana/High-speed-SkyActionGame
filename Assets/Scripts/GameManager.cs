using System.Threading;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

// ゲームシーン全体のマネージャー
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameUIController _ui;
    [SerializeField] public GameParam _param;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private CameraMovement _camera;
    [SerializeField] private SkyBoxScroller _scroll;
    [SerializeField] private ColurnSpawner _colurn;
    [SerializeField] private BoundaryGradation _gradation;
    [SerializeField] private FeatherSpawner _feather;
    private float _timer;
    private PlayerManager _player;
    private bool isClear;
    public bool IsStart { get; private set; }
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

        PositionInit();

        // inputの初期化
        //InputHandler.Instance.Initialize();
        InputHandler.Instance.SetSelectInput();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (InputHandler.Instance.IsConfirm && isClear)
        {
            PositionInit();
            isClear = false;
            return;
        }
        else if (InputHandler.Instance.IsConfirm && !IsStart)
        {
            InputHandler.Instance.SetInGameInput();
            IsStart = true;
            _player.Enabled();
            _camera.enabled = true;
            _scroll.enabled = true;
            _colurn.Enabled();
            _feather.Enabled();
            _gradation.enabled = true;
            Debug.Log("Start!");
        }
        else if (!IsStart)
            return;

        /* スタート後の処理 */
        // カウントダウン
        _timer -= Time.deltaTime;
        _ui.DisplayInGameUI(_timer);
        // 時間が経ったらクリア
        if (_timer < 0)
        {
            _ui.DisplayInGameUI(0.0f);
            IsStart = false;
            // Updateを止める
            _colurn.enabled = false;
            _feather.enabled = false;
            // 停止する
            _player.Stop();
            _gradation.Stop();
            // 柱、羽根を消す
            _colurn.DespawnAll();
            _feather.DespawnAll();
            // プレイヤーを動かす

            // カメラを動かす
            _camera.LookUp(() =>
            {
                _player.Disabled();
                _camera.enabled = false;
                _gradation.enabled = false;
                _scroll.enabled = false;
                Clear();
            });
        }
    }

    // 前進スピード変更
    public void ChangeSpeed(float amount)
    {
        if (amount < 0 && Speed > _param.MinSpeed || amount > 0 && !IsMaxSpeed())
            Speed += amount;
        Speed = Mathf.Min(_param.MaxSpeed, Speed);
    }

    // クリア
    private void Clear()
    {
        Debug.Log("Clear");
        isClear = true;
        _ui.DisplayClearUI();
        InputHandler.Instance.SetSelectInput();
    }

    public bool IsMaxSpeed()
    {
        return Speed >= _param.MaxSpeed;
    }

    private void PositionInit()
    {
        // コンポーネントの初期化
        if (_player == null) _player = Instantiate(playerObj).GetComponent<PlayerManager>();
        _player.Initialize(_camera);
        _camera.Initialize(_player);
        _scroll.Initialize();

        _player.Disabled();
        _camera.enabled = false;
        _scroll.enabled = false;
        _colurn.enabled = false;
        _feather.enabled = false;
        _gradation.enabled = false;

        Speed = _param.ForwardSpeed;
        _timer = _param.LimitTime;
        IsStart = false;
        isClear = false;
        _ui.DisplayStartUI();
    }
}
