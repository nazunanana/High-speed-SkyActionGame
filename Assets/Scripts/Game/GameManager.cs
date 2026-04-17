using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

// ゲームシーン全体のマネージャー
public class GameManager : MonoBehaviour, IInGameDataProvider
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameUIController _ui;
    [SerializeField] internal GameParam _param;
    [SerializeField] private GameObject _playerObj;
    [SerializeField] private CameraMovement _camera;
    [SerializeField] private SkyBoxScroller _scroll;
    [SerializeField] private ColurnSpawner _colurn;
    [SerializeField] private WallController _wall;
    [SerializeField] private FeatherSpawner _feather;
    [SerializeField] private InGameAudio _se;
    private AudioSource _audio;
    private float _timer;
    private PlayerManager _player;
    private bool isEnd;
    private float _playerScore;
    private float _enemyScore;
    private float _enemySpeed;
    private bool _isFadeIn; // BGM
    private bool _isFadeOut; // BGM
    private bool _isStart; // ゲーム中かどうか
    private float _speed; // 前進スピード
    public bool IsStart => _isStart;
    public float Speed => _speed;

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
        // DontDestroyOnLoad(this.gameObject);

        // プレイヤーオブジェクトの生成
        var isExistObj = GameObject.FindWithTag("Player");
        if (isExistObj != null) // 既に存在する場合は削除して生成しなおす
            Destroy(gameObject);

        _audio = GetComponent<AudioSource>();
        _audio.volume = 0;
        _isFadeIn = false;
        _isFadeOut = false;

        PositionInit();
        InputHandler.Instance.SetSelectInput();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (InputHandler.Instance.IsConfirm && isEnd) // クリア/ゲームオーバー画面 → タイトル
        {
            _ui.DisplayToTitleUI(() =>
            {
                SceneManager.LoadScene("TitleScene");
            });
            return;
        }
        else if (!_isStart && !isEnd) // スタート
        {
            _ui.DisplayStartUI(_se, () => 
            {
                if (!_isStart)
                {
                    InputHandler.Instance.SetInGameInput();
                    _player.Enabled();
                    _camera.enabled = true;
                    _colurn.Enabled();
                    _feather.Enabled();
                }
                _isStart = true;
            });
            return;
        }
        else if (!_isStart)
            return;

        // BGMをフェードインさせる
        if (!_isFadeIn)
        {
            _isFadeIn = true;
            _audio.DOKill();
            _audio.DOFade(endValue: 1f, duration: 1.0f);
        }

        /* スタート後の処理 */
        // カウントダウン
        _timer -= Time.deltaTime;
        // 敵速度上昇
        float t = 1 - (_timer / _param.LimitTime);
        _enemySpeed = Mathf.Lerp(_param.FirstSpeedRate, _param.EndSpeedRate, t);
        // 飛距離計算
        _playerScore += _param.BasisSpeed * _speed;
        _enemyScore += _param.BasisSpeed * _enemySpeed;
        // UI表示
        _ui.DisplayInGameUI(_timer, _playerScore, _enemyScore, _se);
        //Debug.Log("pl : " + _playerScore + ", enemy : " + _enemyScore);

        // 敵に追い付かれたらゲームオーバー
        if (_playerScore < _enemyScore)
        {
            _se.OverSE();
            if (!_isFadeOut)
            {
                _isFadeOut = true;
                _audio.DOKill();
                _audio.DOFade(endValue: 0f, duration: 2.0f);
            }
            _ui.DisplayInGameUI(_timer, _playerScore, _enemyScore, _se);
            InputHandler.Instance.SetSelectInput();
            _isStart = false;
            isEnd = true;
            // Updateを止める
            _colurn.enabled = false;
            _feather.enabled = false;
            // 柱、羽根、壁を消す
            _colurn.DespawnAll();
            _feather.DespawnAll();
            _wall.Stop();

            // カメラを動かす
            _camera.Overtake(_param.FadeTime);
            // フェードイン
            _ui.DisplayToOverUI(_timer, _playerScore, _param.FadeTime / 2, () =>
            {
                _player.Disabled();
                _camera.enabled = false;
                _scroll.enabled = false;
            });
        }

        // 時間が経ったらクリア
        if (_timer < 0)
        {
            if (!_isFadeOut)
            {
                _isFadeOut = true;
                _audio.DOKill();
                _audio.DOFade(endValue: 0f, duration: 2.0f);
            }
            _ui.DisplayInGameUI(-1f, _playerScore, _enemyScore, _se);
            InputHandler.Instance.SetSelectInput();
            _isStart = false;
            isEnd = true;
            // Updateを止める
            _colurn.enabled = false;
            _feather.enabled = false;
            // 柱、羽根、壁を消す
            _colurn.DespawnAll();
            _feather.DespawnAll();
            _wall.Stop();

            // カメラを動かす
            _camera.GetAway(_param.FadeTime / 2, () =>
            {
                _se.ClearSE();
                // Updateを止める
                _player.Disabled();
                _camera.enabled = false;
                _scroll.enabled = false;
                _ui.DisplayClearUI(_playerScore);
            });
        }
    }

    // 前進スピード変更
    public void ChangeSpeed(float amount)
    {
        if (amount < 0 && _speed > _param.MinSpeed || amount > 0 && !IsMaxSpeed())
            _speed += amount;
        _speed = Mathf.Max(_param.MinSpeed, _speed);
    }

    public bool IsMaxSpeed()
    {
        return _speed >= _param.MaxSpeed;
    }

    // ダメージを受けた時の処理
    private void PlayerDamage()
    {
        ChangeSpeed(_param.DecreaseSpeed);
        _ui.Damage();
    }

    // スピードアップしたときの処理
    private void PlayerSpeedUp()
    {
        ChangeSpeed(_param.IncreasedSpeed);
        _ui.SpeedUp();
    }

    private void PositionInit()
    {
        // コンポーネントの初期化
        _ui.Initialize();
        if (_player == null) _player = Instantiate(_playerObj).GetComponent<PlayerManager>();
        _player.Initialize(this, _camera);
        _camera.Initialize(_player);
        _scroll.Initialize();

        _player.OnDamage += PlayerDamage;
        _player.OnSpeedUp += PlayerSpeedUp;
        _player.Disabled();
        _camera.enabled = false;
        _scroll.enabled = true;
        _colurn.enabled = false;
        _feather.enabled = false;
        _wall.Initialize();

        _playerScore = 0;
        _enemyScore = 0;
        _enemySpeed = _param.FirstSpeedRate;
        _speed = _param.ForwardSpeed;
        _timer = _param.LimitTime;
        _isStart = false;
        isEnd = false;
        //_ui.DisplayStart_ui();
    }
}
