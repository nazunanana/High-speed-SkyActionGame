using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField] private TitleAudio _se;// 効果音
    [SerializeField] private Image expo1Img; // ルール説明画像
    [SerializeField] private Image expo2Img;
    [SerializeField] private Image expo3Img;
    [SerializeField] private Image fadeImg; // 黒フェード画像
    [SerializeField] private ScriptableObject _inputDataProviderSO;
    private IInputDataProvider _inputData => _inputDataProviderSO as IInputDataProvider;
    private IInputSetting _inputSetting; // 選択画面orインゲーム画面
    private AudioSource _audio;
    private PreparationScene _scene;
    private bool _isStart;
    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        _audio.volume = 0;
        _inputSetting = InputHandler.Instance as IInputSetting;
        if (_inputSetting == null)
        {
            Debug.LogError("InputHandlerが見つかりません。GameInitializerでInputSystemプレハブが生成されているか確認してください。");
            return;
        }

        _inputSetting.SetSelectInput();
        _scene = PreparationScene.Stand;
        expo1Img.enabled = false;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
        Color c = fadeImg.color;
        c.a = 1;
        fadeImg.color = c;
        fadeImg.enabled = true;
        _isStart = false;
    }

    void Update()
    {
        // タイトル画面表示中
        if (_scene == PreparationScene.Stand)
        {
            Sequence seq = DOTween.Sequence();
            if (!DOTween.IsTweening("fadeOut"))
            {
                seq.Append(fadeImg.DOFade(0f, 2.0f)) // フェードアウト
                    .Join(_audio.DOFade(endValue: 1f, duration: 2.0f))
                    .OnComplete(() =>
                    {
                        fadeImg.DOKill();
                        _audio.DOKill();
                        _scene = PreparationScene.Title;
                    })
                    .SetId("fadeOut");
            }
        }
        // 画像切り替え
        if (_inputData.IsConfirm && !_isStart)
        {
            switch (_scene)
            {
                case PreparationScene.Title:
                    HandlerExpo1();
                    break;
                case PreparationScene.Expo1:
                    HandlerExpo2();
                    break;
                case PreparationScene.Expo2:
                    HandlerExpo3();
                    break;
                case PreparationScene.Expo3:
                    HandlerStart();
                    break;
            }
        }
        if (_inputData.IsBack && !_isStart)
        {
            switch (_scene)
            {
                case PreparationScene.Expo1:
                    HandlerTitle();
                    break;
                case PreparationScene.Expo2:
                    HandlerExpo1();
                    break;
                case PreparationScene.Expo3:
                    HandlerExpo2();
                    break;
            }
        }
    }

    // 画面切り替え時の処理
    private void HandlerTitle()
    {
        _se.NextSE();
        _scene = PreparationScene.Title;
        expo1Img.enabled = false;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
    }

    private void HandlerExpo1()
    {
        _se.NextSE();
        _scene = PreparationScene.Expo1;
        expo1Img.enabled = true;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
    }

    private void HandlerExpo2()
    {
        _se.NextSE();
        _scene = PreparationScene.Expo2;
        expo2Img.enabled = true;
        expo3Img.enabled = false;
    }

    private void HandlerExpo3()
    {
        _se.NextSE();
        _scene = PreparationScene.Expo3;
        expo3Img.enabled = true;
    }

    private void HandlerStart()
    {
        _se.GameStartSE();
        _isStart = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(fadeImg.DOFade(1.0f, 2.0f)) // フェードイン
            .Join(_audio.DOFade(endValue: 0f, duration: 2.0f))
            .AppendCallback(() =>
            {
                fadeImg.DOKill();
                _audio.DOKill();
            })
            .OnComplete(() =>
            {
                SceneManager.LoadScene("GameScene");
            });
    }
}

// 画面状態
enum PreparationScene
{
    Stand,
    Title,
    Expo1,
    Expo2,
    Expo3
}
