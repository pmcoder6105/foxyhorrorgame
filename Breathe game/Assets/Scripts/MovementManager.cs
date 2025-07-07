using UnityEngine;

public class MovementManager : MonoBehaviour
{
    [Header("Footstep Audio")]
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;
    public float footstepInterval = 0.5f;
    public float runStepMultiplier = 0.7f;
    public float footstepVolume = 0.8f;

    [Header("Breathing Audio")]
    public AudioSource walkBreathSource;  // Source A
    public AudioSource runBreathSource;   // Source B
    public float fadeSpeed = 2f;
    public float audiosourceVolume = 0.5f;

    private bool isMoving;
    private bool isRunning;
    private float footstepTimer;

    void Start()
    {
        // Start looping breathing clips (they must be set in the AudioSources in the Inspector)
        if (!walkBreathSource.isPlaying)
        {
            walkBreathSource.loop = true;
            walkBreathSource.Play();
        }

        if (!runBreathSource.isPlaying)
        {
            runBreathSource.loop = true;
            runBreathSource.Play();
        }

        // Start with breathing muted
        walkBreathSource.volume = 0f;
        runBreathSource.volume = 0f;
    }

    void Update()
    {
        CheckMovementInput();
        HandleFootsteps();
        UpdateBreathing();
    }

    void CheckMovementInput()
    {
        isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                   Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

        isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;
    }

    void HandleFootsteps()
    {
        if (isMoving)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                PlayFootstep();
                footstepTimer = footstepInterval * (isRunning ? runStepMultiplier : 1f);
            }
        }
        else
        {
            footstepTimer = 0f;
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        int index = Random.Range(0, footstepClips.Length);
        footstepSource.clip = footstepClips[index];
        footstepSource.volume = footstepVolume;
        footstepSource.Play();
    }

    void UpdateBreathing()
    {
        float targetWalkVol = (isMoving && !isRunning) ? audiosourceVolume : 0f;
        float targetRunVol = isRunning ? audiosourceVolume : 0f;

        walkBreathSource.volume = Mathf.MoveTowards(walkBreathSource.volume, targetWalkVol, fadeSpeed * Time.deltaTime);
        runBreathSource.volume = Mathf.MoveTowards(runBreathSource.volume, targetRunVol, fadeSpeed * Time.deltaTime);
    }
}