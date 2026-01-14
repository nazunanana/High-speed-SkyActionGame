using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GameUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Color _timerNormalColor;
    [SerializeField] private Color _timerLastColor;
    [SerializeField] private TextMeshProUGUI _clearText;
    [SerializeField] private Image _startCommand;
    [SerializeField] private Image _retryCommand;

    void Awake()
    {
        _timerText.text = "";
        _clearText.text = "";
        _startCommand.enabled = false;
        _retryCommand.enabled = false;
    }

    internal void DisplayStartUI()
    {
        _timerText.text = "";
        _clearText.text = "";
        _startCommand.enabled = true;
        _retryCommand.enabled = false;
    }

    internal void DisplayInGameUI(float timer)
    {
        if(timer < 5.0f)
            _timerText.color = _timerLastColor;
        else
            _timerText.color = _timerNormalColor;
        _timerText.text = $"Timer : {Mathf.Floor(timer * 10) / 10:0.0}";
        _clearText.text = "";
        _startCommand.enabled = false;
        _retryCommand.enabled = false;
    }

    internal void DisplayClearUI()
    {
        _timerText.text = "";
        _clearText.text = "Game Clear!";
        _startCommand.enabled = false;
        _retryCommand.enabled = true;
    }

        internal void DisplayOverUI()
    {
        _timerText.text = "";
        _clearText.text = "";
        _startCommand.enabled = false;
        _retryCommand.enabled = true;
    }
}
