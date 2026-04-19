using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using DG.Tweening;
using System.Collections;

public class GameUIController : MonoBehaviour
{
    /* インゲームUI */
    [SerializeField] private GameObject _inGameUI;
    [SerializeField] private Image _playerGauge;
    [SerializeField] private Image _enemyGauge;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private Color _timerNormalColor;
    [SerializeField] private Color _timerLastColor;

    /* スタートUI */
    [SerializeField] private Image _startImg;
    [SerializeField] private RectTransform _startTransform;

    /* クリアUI */
    [SerializeField] private GameObject _clear;
    [SerializeField] private TextMeshProUGUI _clearScoreText;
    [SerializeField] private TextMeshProUGUI _clearRankText;
    [SerializeField] private TextGradientPreset[] _rankTextPreset;

    /* ゲームオーバーUI */
    [SerializeField] private GameObject _over;
    [SerializeField] private Image _overPanel;
    [SerializeField] private TextMeshProUGUI _overScoreText;

    /* フェード */
    [SerializeField] private Image _fadeImg;

    private Material plMat;
    private bool _isDisplayingStartUI;
    private bool _isDenger;
    private float lastTimer;

    void Awake()
    {
        plMat = _playerGauge.material;
        Initialize();
    }

    internal void Initialize()
    {
        _timerText.text = "";
        _scoreText.text = "";
        _clearScoreText.text = "";
        _clearRankText.text = "";
        _overScoreText.text = "";
        plMat.SetFloat("_FillAmount", 0);
        plMat.SetFloat("_BlendIntensity", 0);
        plMat.SetFloat("_EmissionIntensity", 0);
        _enemyGauge.material.SetFloat("_FillAmount", 0);
        _inGameUI.SetActive(false);
        _clear.SetActive(false);
        SetAlpha(_overPanel, 0);
        _overPanel.enabled = false;
        _over.SetActive(false);

        Color c = _fadeImg.color;
        c.a = 1;
        _fadeImg.color = c;
        _fadeImg.enabled = true;

        c = _startImg.color;
        c.a = 0;
        _startImg.color = c;
        _startTransform.localPosition = new Vector3(0, 0, 0);
        _startImg.enabled = true;

        _isDisplayingStartUI = false;
        _isDenger = false;
        lastTimer = 5f;
    }

    internal void DisplayStartUI(InGameAudio se, Action onComplete)
    {
        if (_isDisplayingStartUI) return;
        _isDisplayingStartUI = true;

        _inGameUI.SetActive(true);
        _fadeImg.DOKill();
        _startImg.DOKill();
        _startTransform.DOKill();
        Sequence seq = DOTween.Sequence();
        seq.Append(_fadeImg.DOFade(0f, 1.0f))
            .AppendCallback(() => se.StartSE())
            .Append(_startImg.DOFade(1f, 0.5f))
            .Join(_startTransform.DOLocalMove(new Vector3(0f, 20f, 0f), 0.5f))
            .AppendInterval(0.5f)
            .AppendCallback(() => _startTransform.DOKill())
            .Append(_startImg.DOFade(0f, 0.5f))
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }

    internal void DisplayInGameUI(float timer, float plScore, float enScore, InGameAudio se)
    {
        _fadeImg.enabled = false;
        _startImg.enabled = false;
        //_inGameUI.SetActive(true);
        // テキスト
        if (timer < 5.0f)
        {
            if(Mathf.Floor(timer) < lastTimer && timer > 0)
            {
                se.CountSE();
                lastTimer = Mathf.Floor(timer);
            }
            _timerText.color = _timerLastColor;
        }
        else
            _timerText.color = _timerNormalColor;
        _timerText.text = Mathf.Floor(timer+1).ToString();
        _scoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));

        // ゲージ進捗
        float maxScore = GameManager.Instance._param.MaxScore;
        plMat.SetFloat("_FillAmount", Mathf.Clamp01(plScore / maxScore));
        _enemyGauge.material.SetFloat("_FillAmount", Mathf.Clamp01(enScore / maxScore));

        // ゲージ色
        if (DOTween.IsTweening("Damage") || DOTween.IsTweening("SpeedUp"))
        {
            return;
        }
        if(!_isDenger && plScore > 900f && Mathf.Abs(plScore - enScore) < 200f) se.DengerSE();
        _isDenger = plScore > 900f && Mathf.Abs(plScore - enScore) < 200f;
        if (_isDenger)
        {
            _playerGauge.material.SetFloat("_BlendIntensity", 0.7f);
            if (!DOTween.IsTweening("DengerEmission"))
            {
                _playerGauge.material.DOFloat(0.5f, "_EmissionIntensity", 0.5f)
                    .SetEase(Ease.Linear)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetId("DengerEmission");
            }
        }
        else
        {
            _playerGauge.material.SetFloat("_BlendIntensity", 0f);
            if (DOTween.IsTweening("DengerEmission"))
                DOTween.Kill("DengerEmission");
            _playerGauge.material.SetFloat("_EmissionIntensity", 0f);
        }
    }

    internal void DisplayClearUI(float plScore)
    {
        _inGameUI.SetActive(false);
        _clearScoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));
        _clearRankText.enableVertexGradient = true;
        int rankIndex = GetRank(plScore); // ランク算出
        _clearRankText.colorGradient = new VertexGradient( // 色設定
            _rankTextPreset[rankIndex].ColorTop, _rankTextPreset[rankIndex].ColorTop,
            _rankTextPreset[rankIndex].ColorBottom, _rankTextPreset[rankIndex].ColorBottom
        );
        _clearRankText.rectTransform.anchoredPosition = _rankTextPreset[rankIndex].PositionOffset; // 位置調整
        _clearRankText.text = _rankTextPreset[rankIndex].Rank;
        _clear.SetActive(true);
        //_start.enabled = false;
    }

    internal void DisplayToOverUI(float timer, float plScore, float duration, Action onComplete)
    {
        _overPanel.enabled = true;
        _timerText.text = Mathf.Floor(timer).ToString();
        _scoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));
        // 徐々にフェード
        _overPanel.DOFade(0.5f, duration)
            .From(0f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                _overPanel.DOKill();
                _inGameUI.SetActive(false);
                _overScoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));
                _over.SetActive(true);
                onComplete?.Invoke();
            });
    }

    internal void DisplayToTitleUI(Action onComplete)
    {
        _fadeImg.enabled = true;
        _fadeImg.DOKill();
        _fadeImg.DOFade(1f, 1.0f)
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }

    internal void Damage()
    {
        DOTween.Kill("DengerEmission");
        _playerGauge.material.SetFloat("_BlendIntensity", 0.4f);
        plMat.DOFloat(1f, "_BlendIntensity", 0.1f)
            .SetEase(Ease.Linear)
            .SetLoops(4, LoopType.Yoyo)
            .SetId("Damage");
    }

    internal void SpeedUp()
    {
        DOTween.Kill("DengerEmission");
        Sequence seq = DOTween.Sequence();
        seq.Append(plMat.DOFloat(1f, "_EmissionIntensity", 0.2f).SetEase(Ease.Linear))
            .AppendInterval(2f)
            .Append(plMat.DOFloat(0f, "_EmissionIntensity", 0.2f).SetEase(Ease.Linear))
            .SetId("SpeedUp");
    }

    private void SetAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }

    private int GetRank(float plScore)
    {
        if (plScore > 2500f)
            return 0;
        else if (plScore > 2200f)
            return 1;
        else if (plScore > 1900f)
            return 2;
        else
            return 3;
    }
}
