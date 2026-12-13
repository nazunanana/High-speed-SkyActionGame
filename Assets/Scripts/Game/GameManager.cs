using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

// ゲームシーン全体のマネージャー
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameUIController _ui;
    [SerializeField] private GameParam _param;
    [SerializeField] private GameDataProvider _gameData;
    [SerializeField] private GameObject _playerObj;
    [SerializeField] private CameraMovement _camera;
    [SerializeField] private SkyBoxScroller _scroll; // スカイボックスのシェーダー操作
    [SerializeField] private SpawnerBase _obstacle; // 障害物
    [SerializeField] private SpawnerBase _item; // アイテム
    [SerializeField] private WallController _wall; // 左右の半透明な壁
    [SerializeField] private InGameAudio _se;
    [SerializeField] private ScriptableObject _inputDataProviderSO;
    private IInputDataProvider _inputData => _inputDataProviderSO as IInputDataProvider;
    private IInputSetting _inputSetting; // 選択画面orインゲーム画面
    private AudioSource _audio;
    private float _timer; // 制限時間
    private PlayerManager _player;
    private bool _isEnd; // ゲームが終了条件を満たしたかどうか
    private float _playerScore;
    private float _enemyScore;
    private float _enemySpeed;
    private bool _isFadeIn; // BGMをフェードインさせたかどうか
    private bool _isFadeOut; // BGMをフェードアウトさせたかどうか

    private void Awake()
    {
        Initialize();
    }

    // 初期化
    private void Initialize()
    {
        // プレイヤーオブジェクトの生成
        var isExistObj = GameObject.FindWithTag("Player");
        if (isExistObj != null) // 既に存在する場合は削除して生成しなおす
            Destroy(gameObject);

        // BGM, SE設定
        _audio = GetComponent<AudioSource>();
        _audio.volume = 0;
        _isFadeIn = false;
        _isFadeOut = false;

        _inputSetting = InputHandler.Instance as IInputSetting;
        if (_inputSetting == null)
        {
            Debug.LogError("InputHandlerが見つかりません。GameInitializerでInputSystemプレハブが生成されているか確認してください。");
            return;
        }

        PositionInit(); // オブジェクトの位置初期化
        _inputSetting.SetSelectInput(); // スタートするまでアバタの操作無効化
    }

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        // クリア/ゲームオーバー画面 → タイトル
        if (_inputData.IsConfirm && _isEnd)
        {
            _ui.DisplayToTitleUI(() =>
            {
                SceneManager.LoadScene("TitleScene");
            });
            return;
        }
        // スタート演出
        else if (!_gameData.IsStart && !_isEnd)
        {
            _ui.DisplayStartUI(_se, () =>
            {
                if (!_gameData.IsStart)
                {
                    _inputSetting.SetInGameInput();
                    _player.Enabled();
                    _camera.enabled = true;
                    _obstacle.Enabled();
                    _item.Enabled();
                }
                _gameData.SetIsStart(true);
            });
            return;
        }
        else if (!_gameData.IsStart)
            return;

        /* ゲーム中（_gameData.IsStartがTrue）*/

        // スタート後、BGMをフェードインさせる
        if (!_isFadeIn)
        {
            _isFadeIn = true;// BGMをフェードインさせる
            _audio.DOKill();
            _audio.DOFade(endValue: 1f, duration: 1.0f);
        }

        // カウントダウン
        _timer -= Time.deltaTime;
        // 敵速度上昇
        float t = 1 - (_timer / _param.LimitTime);
        _enemySpeed = Mathf.Lerp(_param.FirstSpeedRate, _param.EndSpeedRate, t);
        // 飛距離計算
        _playerScore += _param.BasisSpeed * _gameData.Speed;
        _enemyScore += _param.BasisSpeed * _enemySpeed;
        // UI表示
        _ui.DisplayInGameUI(_timer, _param.MaxScore, _playerScore, _enemyScore, _se);
        //Debug.Log("pl : " + _playerScore + ", enemy : " + _enemyScore);

        // 敵に追い付かれたらゲームオーバー
        if (_playerScore < _enemyScore)
        {
            _se.OverSE();
            if (!_isFadeOut) // BGMをフェードアウトさせる
            {
                _isFadeOut = true;
                _audio.DOKill();
                _audio.DOFade(endValue: 0f, duration: 2.0f);
            }
            // スコアの更新を止める
            _ui.DisplayInGameUI(_timer, _param.MaxScore, _playerScore, _enemyScore, _se);
            // アバタの操作無効化
            _inputSetting.SetSelectInput();
            _gameData.SetIsStart(false);
            _isEnd = true;
            // Updateを止める
            _obstacle.enabled = false;
            _item.enabled = false;
            // 柱、羽根、壁を消す
            _obstacle.DespawnAll();
            _item.DespawnAll();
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
            if (!_isFadeOut) // BGMをフェードアウトさせる
            {
                _isFadeOut = true;
                _audio.DOKill();
                _audio.DOFade(endValue: 0f, duration: 2.0f);
            }
            // スコアの更新を止める
            _ui.DisplayInGameUI(-1f, _param.MaxScore, _playerScore, _enemyScore, _se);
            // アバタの操作無効化
            _inputSetting.SetSelectInput();
            _gameData.SetIsStart(false);
            _isEnd = true;
            // Updateを止める
            _obstacle.enabled = false;
            _item.enabled = false;
            // 柱、羽根、壁を消す
            _obstacle.DespawnAll();
            _item.DespawnAll();
            _wall.Stop();

            // プレイヤーを止める
            _player.Stop(_param.FadeTime);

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
    private void ChangeSpeed(float amount)
    {
        if (amount < 0 && _gameData.Speed > _param.MinSpeed || amount > 0 && !(_gameData.Speed >= _gameData.MaxSpeed))
            _gameData.SetSpeed(Mathf.Max(_param.MinSpeed, _gameData.Speed + amount));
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
        _player.Initialize(_camera);
        _camera.Initialize(_player);
        _scroll.Initialize();

        _player.OnDamage += PlayerDamage;
        _player.OnSpeedUp += PlayerSpeedUp;
        _player.Disabled();
        _camera.enabled = false;
        _scroll.enabled = true;
        _obstacle.enabled = false;
        _item.enabled = false;
        _wall.Initialize();

        _playerScore = 0;
        _enemyScore = 0;
        _enemySpeed = _param.FirstSpeedRate;
        _gameData.SetSpeed(_param.ForwardSpeed);
        _timer = _param.LimitTime;
        _gameData.SetIsStart(false);
        _isEnd = false;
        //_ui.DisplayStart_ui();
    }
}
