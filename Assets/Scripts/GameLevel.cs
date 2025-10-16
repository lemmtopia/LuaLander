using UnityEngine;

public class GameLevel : MonoBehaviour
{
    [SerializeField] private int _levelNumber = 1;
    [SerializeField] private Transform _landerStartPositionTransform;
    [SerializeField] private Transform _cameraStartTargetTransform;
    [SerializeField] private float _zoomedOutOrtographicSize;

    public int GetLevelNumber()
    {
        return _levelNumber;
    }

    public Vector3 GetLanderStartPosition()
    {
        return _landerStartPositionTransform.position;
    }

    public Transform GetCameraStartTargetTransform()
    {
        return _cameraStartTargetTransform;
    }
    
    public float GetZoomedOutOrtographicSize()
	{
        return _zoomedOutOrtographicSize;
	}
}
