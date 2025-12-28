using UnityEngine;

// ゲームシーン全体のマネージャー
public class GameManager : MonoBehaviour
{
    public GameObject playerObj;
    // public CameraMovement _camera;
    // public GazePointController _gaze;
    private PlayerMovement _player;

    public void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        // プレイヤーオブジェクトの生成
        var isExistObj = GameObject.FindWithTag("Player");
        if (isExistObj != null) // 既に存在する場合は削除して生成しなおす
            Destroy(gameObject);

        // コンポーネントの初期化
        _player = Instantiate(playerObj).GetComponent<PlayerMovement>();
        _player.Initialize();
        // _gaze.Initialize(_player);
        // _camera.Initialize(_player);

        // inputの初期化
        // InputHandler.Instance.Initialize();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        InputHandler.Instance.SetInGameInput();
    }

    // public void PositionInit()
    // {
    //     _player.PositionInit();
    //     _gaze.PositionInit();
    //     _camera.PositionInit();
    // }
}
