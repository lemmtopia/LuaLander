using Unity.VisualScripting;
using UnityEngine;

public class LanderVisual : MonoBehaviour
{
    [SerializeField] private ParticleSystem _thrusterParticleSystemLeft;
    [SerializeField] private ParticleSystem _thrusterParticleSystemMiddle;
    [SerializeField] private ParticleSystem _thrusterParticleSystemRight;
    [SerializeField] private GameObject _landerExplosionVFX;

    private void Awake()
	{
        Lander lander = GetComponent<Lander>();

        // Subscribe to events
        lander.OnForwardForce += Lander_OnForwardForce;
        lander.OnRightForce += Lander_OnRightForce;
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnBeforeForce += Lander_OnBeforeForce;

        lander.OnLanded += Lander_OnLand;
	}

    private void Start()
    {
        SetEnableParticleSystem(_thrusterParticleSystemLeft, false);
        SetEnableParticleSystem(_thrusterParticleSystemMiddle, false);
        SetEnableParticleSystem(_thrusterParticleSystemRight, false);
    }
    
    private void SetEnableParticleSystem(ParticleSystem particleSystem, bool enabled)
    {
        // Need to do this because it is not modifiably directly.
		ParticleSystem.EmissionModule emissionModule = particleSystem.emission;
        emissionModule.enabled = enabled;
	}

    private void Lander_OnForwardForce(object sender, System.EventArgs e)
    {
        SetEnableParticleSystem(_thrusterParticleSystemLeft, true);
        SetEnableParticleSystem(_thrusterParticleSystemMiddle, true);
        SetEnableParticleSystem(_thrusterParticleSystemRight, true);
    }

    private void Lander_OnRightForce(object sender, System.EventArgs e)
    {
        SetEnableParticleSystem(_thrusterParticleSystemLeft, true);
        SetEnableParticleSystem(_thrusterParticleSystemMiddle, false);
        SetEnableParticleSystem(_thrusterParticleSystemRight, false);
    }

    private void Lander_OnLeftForce(object sender, System.EventArgs e)
    {
        SetEnableParticleSystem(_thrusterParticleSystemLeft, false);
        SetEnableParticleSystem(_thrusterParticleSystemMiddle, false);
        SetEnableParticleSystem(_thrusterParticleSystemRight, true);
    }

    private void Lander_OnBeforeForce(object sender, System.EventArgs e)
    {
        SetEnableParticleSystem(_thrusterParticleSystemLeft, false);
        SetEnableParticleSystem(_thrusterParticleSystemMiddle, false);
        SetEnableParticleSystem(_thrusterParticleSystemRight, false);
    }
    
    private void Lander_OnLand(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.Type)
        {
            case Lander.LandingType.WrongArea:
            case Lander.LandingType.TooFast:
            case Lander.LandingType.TooSteep:
                // Crash
                Instantiate(_landerExplosionVFX, transform.position, Quaternion.identity);
                this.gameObject.SetActive(false);
                break;
		}
    }
}
