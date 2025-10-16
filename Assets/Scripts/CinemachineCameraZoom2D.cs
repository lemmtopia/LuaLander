using Cinemachine;
using UnityEngine;

public class CinemachineCameraZoom2D : MonoBehaviour
{
    private static CinemachineCameraZoom2D _instance;
    public static CinemachineCameraZoom2D Instance => _instance;

    [SerializeField] private CinemachineVirtualCamera _cinemachineCamera;

    private const float _NORMAL_ORTOGRAPHIC_SIZE = 8f;

    private float _targetOrtographicSize;

    private void Awake()
    {
        _instance = this;
    }

    private void Update()
    {
        float zoomSpeed = 2f;
        _cinemachineCamera.m_Lens.OrthographicSize = Mathf.Lerp(_cinemachineCamera.m_Lens.OrthographicSize, _targetOrtographicSize, Time.deltaTime * zoomSpeed);
    }

    public void SetTargetOrtographicSize(float newSize)
    {
        _targetOrtographicSize = newSize;
    }

    public void SetNormalOrtographicSize()
	{
        SetTargetOrtographicSize(_NORMAL_ORTOGRAPHIC_SIZE);
	}
}
