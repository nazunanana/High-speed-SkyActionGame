using UnityEngine;
using TMPro;

public class GameUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _clearText;

    void Awake()
    {
        _timerText.text = "";
        _clearText.text = "";
    }

    internal void DisplayStartUI()
    {
        _timerText.text = "";
        _clearText.text = "";
    }

    internal void DisplayInGameUI(float timer)
    {
        _timerText.text = $"Timer : {Mathf.Floor(timer * 10) / 10:0.0}";
        _clearText.text = "";
    }

    internal void DisplayClearUI()
    {
        _timerText.text = "";
        _clearText.text = "Game Clear!";
    }

        internal void DisplayOverUI()
    {
        _timerText.text = "";
        _clearText.text = "";
    }
}
