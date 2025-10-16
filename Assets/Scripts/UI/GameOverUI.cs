using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private TextMeshProUGUI _scoreTextMesh;

    private void Awake()
    {
        _mainMenuButton.onClick.AddListener(() =>
        {
            SceneLoader.LoadScene(SceneLoader.Scene.MainMenuScene);
        });
    }
    
    private void Start()
	{
        _scoreTextMesh.text = "Final score: " + GameManager.GetScore();
	}
}
