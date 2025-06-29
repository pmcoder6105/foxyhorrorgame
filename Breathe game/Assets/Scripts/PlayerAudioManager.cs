using UnityEngine;
using System.Collections;

public class PlayerAudioManager : MonoBehaviour
{
    public AudioSource ambientSource;     // Normal, moderate, fast breathing (swapped by movement)
    public AudioSource heartbeatSource;   // Looping heartbeat
    public AudioSource gaspSource;        // One-shot gasp
    public AudioSource exhaleSource;      // One-shot exhale

    public AudioClip normalBreath;
    public AudioClip moderateBreath;
    public AudioClip fastBreath;
    public AudioClip[] gaspClips;
    public AudioClip exhaleClip;
    public AudioClip heartbeatClip;

    public float fadeSpeed = 1.5f;
    public float maxHeartbeatVolume = 1f;
    public float heartbeatRampSpeed = 0.3f;

    private bool isHoldingBreath = false;
    private float breathHoldTimer = 0f;

    public enum MovementState { Idle, Walking, Running }
    private MovementState currentState = MovementState.Idle;

    void Start()
    {
        ambientSource.clip = normalBreath;
        ambientSource.loop = true;
        ambientSource.Play();

        heartbeatSource.clip = heartbeatClip;
        heartbeatSource.loop = true;
        heartbeatSource.volume = 0f;
        heartbeatSource.Play();
    }

    void Update()
    {
        // Breath hold ramp logic
        if (isHoldingBreath)
        {
            breathHoldTimer += Time.deltaTime;
            heartbeatSource.volume = Mathf.Lerp(0f, maxHeartbeatVolume, breathHoldTimer * heartbeatRampSpeed);
            ambientSource.volume = Mathf.Lerp(ambientSource.volume, 0f, Time.deltaTime * fadeSpeed);
        }
        else
        {
            breathHoldTimer = 0f;
            heartbeatSource.volume = Mathf.Lerp(heartbeatSource.volume, 0f, Time.deltaTime * fadeSpeed);
        }
    }

    public void SetMovementState(MovementState state)
    {
        if (state == currentState || isHoldingBreath) return;

        currentState = state;

        switch (state)
        {
            case MovementState.Idle:
                ambientSource.clip = normalBreath;
                break;
            case MovementState.Walking:
                ambientSource.clip = moderateBreath;
                break;
            case MovementState.Running:
                ambientSource.clip = fastBreath;
                break;
        }

        ambientSource.Play();
    }

    public void StartBreathHold()
    {
        if (isHoldingBreath) return;

        isHoldingBreath = true;
        gaspSource.PlayOneShot(gaspClips[Random.Range(0, gaspClips.Length)]);
    }

    public void StopBreathHold()
    {
        if (!isHoldingBreath) return;

        isHoldingBreath = false;
        exhaleSource.PlayOneShot(exhaleClip);
        ambientSource.volume = 1f;
    }
    
    public void UpdateBreathHoldIntensity(float normalized)
    {
        // Clamp input to avoid overflow
        normalized = Mathf.Clamp01(normalized);

        // Increase heartbeat volume based on breath-hold intensity
        heartbeatSource.volume = Mathf.Lerp(0f, maxHeartbeatVolume, normalized);

        // Fade out ambient breathing during breath hold
        ambientSource.volume = Mathf.Lerp(ambientSource.volume, 0f, Time.deltaTime * fadeSpeed);
    }
}