using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Image expo1Img;
    [SerializeField] private Image expo2Img;
    [SerializeField] private Image expo3Img;
    [SerializeField] private Image fadeImg;
    private PreparationScene _scene;
    private bool _isStart;
    void Awake()
    {
        InputHandler.Instance.SetSelectInput();
        _scene = PreparationScene.Title;
        expo1Img.enabled = false;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
        Color c = fadeImg.color;
        c.a = 0;
        fadeImg.color = c;
        fadeImg.enabled = true;
        _isStart = false;
    }

    void Update()
    {
        if (InputHandler.Instance.IsConfirm && !_isStart)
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

        if (InputHandler.Instance.IsBack && !_isStart)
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

    private void HandlerTitle()
    {
        _scene = PreparationScene.Title;
        expo1Img.enabled = false;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
    }

    private void HandlerExpo1()
    {
        _scene = PreparationScene.Expo1;
        expo1Img.enabled = true;
        expo2Img.enabled = false;
        expo3Img.enabled = false;
    }

    private void HandlerExpo2()
    {
        _scene = PreparationScene.Expo2;
        expo2Img.enabled = true;
        expo3Img.enabled = false;
    }

    private void HandlerExpo3()
    {
        _scene = PreparationScene.Expo3;
        expo3Img.enabled = true;
    }

    private void HandlerStart()
    {
        _isStart = true;
        fadeImg.DOFade(1.0f, 2.0f)
        .OnComplete(() =>
        {
            SceneManager.LoadScene("GameScene");
        });
    }
}

enum PreparationScene
{
    Title,
    Expo1,
    Expo2,
    Expo3
}
