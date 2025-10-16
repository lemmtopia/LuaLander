using TMPro;
using UnityEngine;

public class LandingPadVisual : MonoBehaviour
{
    [SerializeField] private TextMeshPro _scoreMultiplierTextMesh;

    private void Awake()
	{
        LandingPad landingPad = GetComponent<LandingPad>();
        _scoreMultiplierTextMesh.text = "x" + landingPad.GetScoreMultiplier().ToString();
	}
}
