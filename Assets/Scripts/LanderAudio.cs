using System;
using UnityEngine;

public class LanderAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _thrusterAudioSource;

    private Lander _lander;

    private void Start()
    {
        _lander = GetComponent<Lander>();
        _lander.OnBeforeForce += Lander_OnBeforeForce;
        _lander.OnForwardForce += Lander_OnForwardForce;
        _lander.OnLeftForce += Lander_OnLeftForce;
        _lander.OnRightForce += Lander_OnRightForce;

        _thrusterAudioSource.Pause();

        SoundManager.Instance.OnSoundVolumeChanged += SoundManager_OnSoundVolumeChanged;
    }

    private void SoundManager_OnSoundVolumeChanged(object sender, EventArgs e)
    {
        _thrusterAudioSource.volume = SoundManager.Instance.GetSoundVolumeNormalized();
    }

    private void Lander_OnBeforeForce(object sender, EventArgs e)
    {
        if (_thrusterAudioSource.isPlaying)
        {
            _thrusterAudioSource.Pause();
        }
    }

    private void Lander_OnRightForce(object sender, EventArgs e)
    {
        if (!_thrusterAudioSource.isPlaying)
        {
            _thrusterAudioSource.Play();
        }
    }

    private void Lander_OnLeftForce(object sender, EventArgs e)
    {
        if (!_thrusterAudioSource.isPlaying)
        {
            _thrusterAudioSource.Play();
        }
    }

    private void Lander_OnForwardForce(object sender, EventArgs e)
    {
        if (!_thrusterAudioSource.isPlaying)
        {
            _thrusterAudioSource.Play();
        }
    }
}
