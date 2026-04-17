using UnityEngine;

public class PlayerSE : MonoBehaviour
{
    [SerializeField] AudioClip _featherSE;
    [SerializeField] AudioClip _damageSE;
    [SerializeField] AudioClip _speedUpSE;
    private AudioSource _audio;
    private PlayerManager _manager;

    internal void Initialize(PlayerManager manager)
    {
        _audio = GetComponent<AudioSource>();
        _manager = manager;

        _manager.OnDamage += DamageSE;
        _manager.OnSpeedUp += GetFeatherSE;
    }

    internal void FeatherSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_featherSE);
    }

    internal void DamageSE()
    {
        Debug.Log("DamageSE");
        _audio.volume = 1f;
        _audio.PlayOneShot(_damageSE);
    }

    internal void SpeedUpSE()
    {
        _audio.volume = 1f;
        _audio.PlayOneShot(_speedUpSE);
    }

    private void GetFeatherSE()
    {
        FeatherSE();
        SpeedUpSE();
    }
}
