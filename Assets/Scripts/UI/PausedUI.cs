using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PausedUI : MonoBehaviour
{
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private Button _soundVolumeMenuButton;
    [SerializeField] private Button _musicVolumeMenuButton;

    [SerializeField] private TextMeshProUGUI _soundVolumeTextMesh;
    [SerializeField] private TextMeshProUGUI _musicVolumeTextMesh;

	private void Awake()
	{
        _resumeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.UnpauseGame();
        });

        _mainMenuButton.onClick.AddListener(() =>
        {
            GameManager.ResetStaticData();
            SceneLoader.LoadScene(SceneLoader.Scene.MainMenuScene);
        });

        _soundVolumeMenuButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeSoundVolume();
            _soundVolumeTextMesh.text = "SOUND " + SoundManager.Instance.GetSoundVolume();
        });

        _musicVolumeMenuButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeMusicVolume();
            _musicVolumeTextMesh.text = "MUSIC " + MusicManager.Instance.GetMusicVolume();
        });
	}

    private void Start()
    {
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused += GameManager_OnGameUnpaused;

        _soundVolumeTextMesh.text = "SOUND " + SoundManager.Instance.GetSoundVolume();
        _musicVolumeTextMesh.text = "MUSIC " + MusicManager.Instance.GetMusicVolume();

        Hide();
    }
    
    private void GameManager_OnGamePaused(object sender, EventArgs e)
	{
        Show();
	}

    private void GameManager_OnGameUnpaused(object sender, EventArgs e)
    {
        Hide();
    }

	private void Show()
    {
        this.gameObject.SetActive(true);
    }
    
    private void Hide()
	{
        this.gameObject.SetActive(false);
	}
}
