using UnityEngine;

public class InGameAudio : MonoBehaviour
{
    [SerializeField] AudioClip _startSE;
    [SerializeField] AudioClip _clearSE;
    [SerializeField] AudioClip _overSE;
    [SerializeField] AudioClip _dengerSE;
    [SerializeField] AudioClip _countSE;
    private AudioSource _audio;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    internal void StartSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_startSE);
    }

    internal void ClearSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_clearSE);
    }

    internal void OverSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_overSE);
    }

    internal void DengerSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_dengerSE);
    }

    internal void CountSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_countSE);
    }
}
