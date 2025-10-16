using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager _instance;
    public static SoundManager Instance => _instance;

    public event EventHandler OnSoundVolumeChanged;

    private static int _soundVolume = 5;

    private const int _SOUND_VOLUME_MAX = 10;

    [SerializeField] private AudioClip _fuelPickupAudioClip;
    [SerializeField] private AudioClip _coinPickupAudioClip;
    [SerializeField] private AudioClip _landingSuccessPickupAudioClip;
    [SerializeField] private AudioClip _crashLandingPickupAudioClip;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;
        Lander.Instance.OnFuelPickup += Lander_OnFuelPickup;
        Lander.Instance.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.Type)
        {
            case Lander.LandingType.Successful:
                AudioSource.PlayClipAtPoint(_landingSuccessPickupAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized());
                break;
            default:
                AudioSource.PlayClipAtPoint(_crashLandingPickupAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized());
                break;
        }
    }

    private void Lander_OnFuelPickup(object sender, EventArgs e)
    {
        AudioSource.PlayClipAtPoint(_fuelPickupAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized());
    }

    private void Lander_OnCoinPickup(object sender, EventArgs e)
    {
        AudioSource.PlayClipAtPoint(_coinPickupAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized());
    }

    public void ChangeSoundVolume()
    {
        _soundVolume = (_soundVolume + 1) % _SOUND_VOLUME_MAX;
        OnSoundVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetSoundVolume()
    {
        return _soundVolume;
    }
    
    public float GetSoundVolumeNormalized()
    {
        return ((float)_soundVolume) / _SOUND_VOLUME_MAX;
    }
}
