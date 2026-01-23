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

    // /* スタートUI */
    // [SerializeField] private Image _start;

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
        //_start.enabled = false;
        SetAlpha(_overPanel, 0);
        _overPanel.enabled = false;
        _over.SetActive(false);

        Color c = _fadeImg.color;
        c.a = 1;
        _fadeImg.color = c;
        _fadeImg.enabled = true;
    }

    internal void DisplayStartUI(Action onComplete)
    {
        _fadeImg.DOFade(0f, 1.0f)
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }

    internal void DisplayInGameUI(float timer, float plScore, float enScore)
    {
        //_start.enabled = false;
        _inGameUI.SetActive(true);
        // テキスト
        if (timer < 5.0f)
            _timerText.color = _timerLastColor;
        else
            _timerText.color = _timerNormalColor;
        _timerText.text = Mathf.Floor(timer).ToString();
        _scoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));

        // ゲージ進捗
        float maxScore = GameManager.Instance.param.MaxScore;
        plMat.SetFloat("_FillAmount", Mathf.Clamp01(plScore / maxScore));
        _enemyGauge.material.SetFloat("_FillAmount", Mathf.Clamp01(enScore / maxScore));

        // ゲージ色
        if (DOTween.IsTweening("Damage") || DOTween.IsTweening("SpeedUp"))
        {
            return;
        }
        bool isDenger = plScore > 900f && Mathf.Abs(plScore - enScore) < 200f;
        if (isDenger)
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
                _inGameUI.SetActive(false);
                _overScoreText.text = String.Format("{0:#,0}", Mathf.Floor(plScore));
                _over.SetActive(true);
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
