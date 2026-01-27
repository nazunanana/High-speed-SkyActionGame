using UnityEngine;

public class TitleAudio : MonoBehaviour
{
    [SerializeField] AudioClip _nextSE;
    [SerializeField] AudioClip _gameStartSE;
    private AudioSource _audio;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    internal void NextSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_nextSE);
    }

    internal void GameStartSE()
    {
        _audio.volume = 1.2f;
        _audio.PlayOneShot(_gameStartSE);
    }
}
