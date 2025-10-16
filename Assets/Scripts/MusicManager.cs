using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager _instance;
    public static MusicManager Instance => _instance;

    private AudioSource _musicAudioSource;
    private static float _musicTime = 0f;

    private static int _musicVolume = 3;

    private const int _MUSIC_VOLUME_MAX = 10;

    private void Awake()
    {
        _instance = this;

        _musicAudioSource = GetComponent<AudioSource>();
        _musicAudioSource.time = _musicTime;
    }

    private void Start()
    {
        _musicAudioSource.volume = GetMusicVolumeNormalized();
    }

    private void Update()
    {
        _musicTime = _musicAudioSource.time;
    }

    public void ChangeMusicVolume()
    {
        _musicVolume = (_musicVolume + 1) % _MUSIC_VOLUME_MAX;
        _musicAudioSource.volume = GetMusicVolumeNormalized();
    }

    public int GetMusicVolume()
    {
        return _musicVolume;
    }
    
    public float GetMusicVolumeNormalized()
    {
        return ((float)_musicVolume) / _MUSIC_VOLUME_MAX;
    }
}
