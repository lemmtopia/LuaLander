using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LandedUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _titleTextMesh;
    [SerializeField] private TextMeshProUGUI _statsTextMesh;
    [SerializeField] private TextMeshProUGUI _nextButtonTextMesh;
    [SerializeField] private Button _nextButton;

    private Action _nextButtonClickAction;

    private void Awake()
	{
        _nextButton.onClick.AddListener(() =>
        {
            _nextButtonClickAction();
        });
	}

    private void Start()
    {
        Lander.Instance.OnLanded += Lander_OnLand;
        Hide();
    }

	private void Lander_OnLand(object sender, Lander.OnLandedEventArgs e)
    {
        if (e.Type == Lander.LandingType.Successful)
        {
            _titleTextMesh.text = "SUCCESSFUL LANDING!";
            _nextButtonClickAction = () => { GameManager.GoToNextLevel(); };
            _nextButtonTextMesh.text = "CONTINUE";
        }
        else
        {
            _titleTextMesh.text = "<color=#ff0000>CRASH!</color>";
            _nextButtonClickAction = () => { GameManager.RestartCurrentLevel(); };
            _nextButtonTextMesh.text = "RESTART";
        }

        _statsTextMesh.text = Mathf.RoundToInt(e.LandingSpeed) + "\n" +
            Mathf.RoundToInt(e.DotVector) + "\n" +
            "x" + e.ScoreMultitplier + "\n" +
            e.Score;

        Show();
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
