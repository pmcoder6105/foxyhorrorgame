using UnityEngine;

[RequireComponent(typeof(PlayerAudioManager))]
public class BreatheInputHandler : MonoBehaviour
{
    public float maxBreathHoldTime = 10f;
    public KeyCode breathKey = KeyCode.Space;

    private bool isHolding = false;
    private float breathHoldDuration = 0f;
    private PlayerAudioManager audioManager;

    public bool IsHoldingBreath => isHolding;

    void Start()
    {
        audioManager = GetComponent<PlayerAudioManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(breathKey))
        {
            StartHolding();
        }

        if (Input.GetKey(breathKey))
        {
            ContinueHolding();
        }

        if (Input.GetKeyUp(breathKey))
        {
            ReleaseBreath();
        }
    }

    void StartHolding()
    {
        if (isHolding) return;

        isHolding = true;
        breathHoldDuration = 0f;
        audioManager.StartBreathHold();
    }

    void ContinueHolding()
    {
        if (!isHolding) return;

        breathHoldDuration += Time.deltaTime;

        if (breathHoldDuration >= maxBreathHoldTime)
        {
            Debug.Log("Overheld breath — trigger fail state");
            ReleaseBreath();
            // Optional: Trigger player death or warning
        }
    }

    void ReleaseBreath()
    {
        if (!isHolding) return;

        isHolding = false;
        audioManager.StopBreathHold();
    }
}