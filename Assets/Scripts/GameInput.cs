using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    private static GameInput _instance;
    public static GameInput Instance => _instance;

    public event EventHandler OnMenuButtonPressed;

    private LanderInputActions _inputActions;

    private void Awake()
    {
        _instance = this;

        _inputActions = new LanderInputActions();
        _inputActions.Enable();

        _inputActions.Player.Menu.performed += Menu_Performed;
    }

	private void OnDestroy()
	{
        _inputActions.Disable();
	}

	public bool IsForwardActionPressed()
    {
        return _inputActions.Player.LanderForward.IsPressed();
    }

    public bool IsRightActionPressed()
    {
        return _inputActions.Player.LanderRight.IsPressed();
    }

    public bool IsLeftActionPressed()
    {
        return _inputActions.Player.LanderLeft.IsPressed();
    }
    
    private void Menu_Performed(UnityEngine.InputSystem.InputAction.CallbackContext callback)
    {
        OnMenuButtonPressed?.Invoke(this, EventArgs.Empty);
	}
}
