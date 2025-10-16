using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _statsTextMesh;
    [SerializeField] private Image _fuelAmountImage;
    [SerializeField] private GameObject _speedLeftArrowGameObject;
    [SerializeField] private GameObject _speedRightArrowGameObject;
    [SerializeField] private GameObject _speedDownArrowGameObject;
    [SerializeField] private GameObject _speedUpArrowGameObject;

    private void Update()
	{
        UpdateStatsTextMesh();
	}

    private void UpdateStatsTextMesh()
    {
        _speedLeftArrowGameObject.SetActive(Lander.GetSpeedX() < 0);
        _speedRightArrowGameObject.SetActive(Lander.GetSpeedX() > 0);
        _speedDownArrowGameObject.SetActive(Lander.GetSpeedY() < 0);
        _speedUpArrowGameObject.SetActive(Lander.GetSpeedY() > 0);

        float speedVisualMultiplier = 10f;

        _statsTextMesh.text = GameManager.GetCurrentLevelIndex() + "\n" +
            GameManager.GetScore() + "\n" +
            Mathf.Round(GameManager.GetTime()) + "\n" +
            Mathf.Abs(Mathf.Round(Lander.GetSpeedX()) * speedVisualMultiplier) + "\n" +
            Mathf.Abs(Mathf.Round(Lander.GetSpeedY()) * speedVisualMultiplier);

        _fuelAmountImage.fillAmount = Lander.GetFuelAmountNormalized();
    }
}
