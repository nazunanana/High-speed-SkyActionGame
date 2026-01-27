using UnityEngine;

public class PlayerSE : MonoBehaviour
{
    [SerializeField] AudioClip _featherSE;
    [SerializeField] AudioClip _colurnSE;
    [SerializeField] AudioClip _speedUpSE;
    private AudioSource _audio;

    internal void Initialize()
    {
        _audio = GetComponent<AudioSource>();
    }

    internal void FeatherSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_featherSE);
    }

    internal void ColurnSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_colurnSE);
    }

    internal void SpeedUpSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_speedUpSE);
    }
}
