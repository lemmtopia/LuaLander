using System;
using System.Collections.Generic;
using Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    
    private static int _currentLevelIndex = 1;
    private static int _score;

    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;

    [SerializeField] private List<GameLevel> _levels;
    [SerializeField] private CinemachineVirtualCamera _cinemachineCamera;

    private float _time;

    private bool _isTimerActive;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        Lander.Instance.OnStateChange += Lander_OnStateChange;

        GameInput.Instance.OnMenuButtonPressed += GameInput_OnMenuButtonPressed;

        LoadCurrentLevel();
    }

    private void Update()
    {
        if (_isTimerActive)
        {
            _time += Time.deltaTime;
        }
    }

    public static void ResetStaticData()
    {
        _currentLevelIndex = 1;
        _score = 0;
	}

    private GameLevel GetGameLevel()
	{
        foreach (GameLevel level in _levels)
        {
            if (_currentLevelIndex == level.GetLevelNumber())
            {
                return level;
            }
        }

        return null;
	}

    private void LoadCurrentLevel()
    {
        GameLevel level = GetGameLevel();
        if (level == null)
        {
            SceneLoader.LoadScene(SceneLoader.Scene.GameOverScene);
        }
        else
		{
            GameLevel spawnedLevel = Instantiate(level, Vector3.zero, Quaternion.identity);
            Lander.Instance.transform.position = spawnedLevel.GetLanderStartPosition();

            _cinemachineCamera.m_Follow = spawnedLevel.GetCameraStartTargetTransform();
            CinemachineCameraZoom2D.Instance.SetTargetOrtographicSize(spawnedLevel.GetZoomedOutOrtographicSize());
        }
    }

    public static void RestartCurrentLevel()
    {
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }

    public static int GetCurrentLevelIndex()
	{
        return _currentLevelIndex;
	}
    
    public static void GoToNextLevel()
    {
        _currentLevelIndex++;
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
	}

    public static void AddScore(int amount)
    {
        _score += amount;
    }

    public static int GetScore()
    {
        return _score;
    }

    public static float GetTime()
    {
        return _instance._time;
    }

    private void Lander_OnStateChange(object sender, Lander.OnStateChangeArgs e)
    {
        _isTimerActive = e.State == Lander.LanderState.Normal;

        if (e.State == Lander.LanderState.Normal)
        {
            _cinemachineCamera.m_Follow = Lander.Instance.transform;
            CinemachineCameraZoom2D.Instance.SetNormalOrtographicSize();
        }
    }

    private void GameInput_OnMenuButtonPressed(object sender, EventArgs e)
	{
        PauseUnpauseGame();
	}

    public void PauseUnpauseGame()
    {
        if (Time.timeScale == 1f)
        {
            // Should pause
            PauseGame();
        }
        else
        {
            // Should unpause
            UnpauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }
    
    public void UnpauseGame()
	{
        Time.timeScale = 1f;
        OnGameUnpaused?.Invoke(this, EventArgs.Empty);
	}
}
