using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    private static Lander _instance;
    public static Lander Instance => _instance;

    private const float _GRAVITY_NORMAL = 0.7f;

    public event EventHandler OnForwardForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnBeforeForce;

    public event EventHandler OnCoinPickup;
    public event EventHandler OnFuelPickup;

    public event EventHandler<OnStateChangeArgs> OnStateChange;
    public class OnStateChangeArgs : EventArgs
	{
        public LanderState State;
	}


    public event EventHandler<OnLandedEventArgs> OnLanded;
    public class OnLandedEventArgs : EventArgs
    {
        public LandingType Type;
        public float LandingSpeed;
        public float DotVector;
        public int ScoreMultitplier;
        public int Score;
    }

    public enum LandingType
    {
        Successful,
        WrongArea,
        TooSteep,
        TooFast
    }

    public enum LanderState
    {
        WaitingToStart,
        Normal,
        GameOver
    }

    private Rigidbody2D _rb;
    private float _fuelAmount = 10f;
    private float _fuelAmountMax = 10f;
    private LanderState _state;

    private void Awake()
    {
        _instance = this;

        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0;
    }

    private void Start()
	{
        _fuelAmount = _fuelAmountMax;
        _state = LanderState.WaitingToStart;
	}

    private void FixedUpdate()
    {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        if (_fuelAmount <= 0)
        {
            // No fuel
            return;
        }

        float forwardForce = 600f;
        float turnSpeed = 150f;

        switch (_state)
        {
            case LanderState.WaitingToStart:
                if (GameInput.Instance.IsForwardActionPressed() || GameInput.Instance.IsRightActionPressed() || GameInput.Instance.IsLeftActionPressed())
                {
                    _state = LanderState.Normal;
                    _rb.gravityScale = _GRAVITY_NORMAL;

                    SetStateAndInvoke(LanderState.Normal);
                }

                break;
            case LanderState.Normal:
                if (GameInput.Instance.IsForwardActionPressed())
                {
                    _rb.AddForce(forwardForce * transform.up * Time.deltaTime);

                    float fuelDecreaseAmount = 1f;
                    DecreaseFuel(fuelDecreaseAmount);

                    OnForwardForce?.Invoke(this, EventArgs.Empty);
                }

                if (GameInput.Instance.IsRightActionPressed()|| GameInput.Instance.IsLeftActionPressed())
                {
                    // Decrease fuel sideways
                    float fuelDecreaseAmount = 0.5f;
                    DecreaseFuel(fuelDecreaseAmount);
                }

                if (GameInput.Instance.IsRightActionPressed())
                {
                    float turnDirection = -1;
                    _rb.AddTorque(turnSpeed * turnDirection * Time.deltaTime);

                    OnRightForce?.Invoke(this, EventArgs.Empty);
                }

                if (GameInput.Instance.IsLeftActionPressed())
                {
                    float turnDirection = 1;
                    _rb.AddTorque(turnSpeed * turnDirection * Time.deltaTime);

                    OnLeftForce?.Invoke(this, EventArgs.Empty);
                }
                break;
            case LanderState.GameOver:
                break;
        }

        //Debug.Log("Fuel: " + _fuelAmount.ToString());
    }
    
    private void SetStateAndInvoke(LanderState newState)
    {
        _state = newState;

		OnStateChange?.Invoke(this, new OnStateChangeArgs
        {
            State = _state
        });
	}

    private void DecreaseFuel(float amount)
	{
        _fuelAmount -= amount * Time.deltaTime;
	}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        LandingPad landingPad;
        if (!collision.gameObject.TryGetComponent<LandingPad>(out landingPad))
        {
            // Terrain crash
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                Type = LandingType.WrongArea,
                LandingSpeed = 0,
                DotVector = 0,
                ScoreMultitplier = 0,
                Score = 0
            });

            SetStateAndInvoke(LanderState.GameOver);
            return;
        }

        float magnitudeToLandMax = 4f;
        float landingMagnitude = collision.relativeVelocity.magnitude;
        if (landingMagnitude > magnitudeToLandMax)
        {
            // Land on the pad, but hard crash
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                Type = LandingType.Successful,
                LandingSpeed = landingMagnitude,
                DotVector = 0,
                ScoreMultitplier = 0,
                Score = 0
            });

            SetStateAndInvoke(LanderState.GameOver);
            return;
        }

        float landingDotProduct = Vector2.Dot(Vector2.up, transform.up);
        float dotProductToLandMin = 0.9f;
        if (landingDotProduct <= dotProductToLandMin)
        {
            // Land on the pad, but steep crash
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                Type = LandingType.Successful,
                LandingSpeed = landingMagnitude,
                DotVector = landingDotProduct,
                ScoreMultitplier = 0,
                Score = 0
            });

            SetStateAndInvoke(LanderState.GameOver);
            return;
        }

        // Calculate angle score
        float landingAngleScoreMax = 100f;
        float landingAngleScoreMultiplier = 10f;
        float landingAngleScore = landingAngleScoreMax - Mathf.Abs(landingDotProduct - 1f) * landingAngleScoreMultiplier * landingAngleScoreMax;

        // Calculate speed score
        float landingSpeedScoreMax = 100f;
        float landingSpeedScore = landingSpeedScoreMax * (magnitudeToLandMax - landingMagnitude);

        // Calculate final landing score
        int scoreMultipler = landingPad.GetScoreMultiplier();
        int score = Mathf.RoundToInt((landingAngleScore + landingSpeedScore) * scoreMultipler);
        Debug.Log("Score: " + score.ToString());

        GameManager.AddScore(score);

        OnLanded?.Invoke(this, new OnLandedEventArgs
        {
            Type = LandingType.Successful,
            LandingSpeed = landingMagnitude,
            DotVector = landingDotProduct,
            ScoreMultitplier = scoreMultipler,
            Score = score
        });

        SetStateAndInvoke(LanderState.GameOver);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        FuelPickup fuelPickup;
        if (collision.gameObject.TryGetComponent<FuelPickup>(out fuelPickup))
        {
            float addFuelAmount = 10f;
            _fuelAmount += addFuelAmount;
            _fuelAmount = Mathf.Min(_fuelAmount, _fuelAmountMax);

            fuelPickup.DestroySelf();

            OnFuelPickup?.Invoke(this, EventArgs.Empty);
        }

        CoinPickup coinPickup;
        if (collision.gameObject.TryGetComponent<CoinPickup>(out coinPickup))
        {
            int addScoreAmount = 50;
            GameManager.AddScore(addScoreAmount);

            coinPickup.DestroySelf();

            OnCoinPickup?.Invoke(this, EventArgs.Empty);
        }
    }

    public static float GetSpeedX()
    {
        return _instance._rb.linearVelocityX;
    }

    public static float GetSpeedY()
    {
        return _instance._rb.linearVelocityY;
    }

    public static float GetFuelAmount()
    {
        return _instance._fuelAmount;
    }
    
    public static float GetFuelAmountNormalized()
	{
        return _instance._fuelAmount / _instance._fuelAmountMax;
	}
}
