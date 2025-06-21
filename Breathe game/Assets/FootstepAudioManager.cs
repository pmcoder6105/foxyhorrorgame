using UnityEngine;
using System.Collections;

public class FootstepAudioManager : MonoBehaviour
{
    public AudioClip[] footstepClips;
    public AudioSource footstepSource;
    public float walkStepDelay = 0.5f;
    public float runStepDelay = 0.25f;
    public KeyCode runKey = KeyCode.LeftShift;
    public CharacterController characterController;

    private Coroutine footstepRoutine;

    void Update()
    {
        bool isMoving = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                         Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)) &&
                        characterController.velocity.magnitude > 0.1f;

        if (isMoving && footstepRoutine == null)
        {
            footstepRoutine = StartCoroutine(FootstepLoop());
        }
        else if (!isMoving && footstepRoutine != null)
        {
            StopCoroutine(footstepRoutine);
            footstepRoutine = null;
        }
    }

    IEnumerator FootstepLoop()
    {
        while (true)
        {
            PlayFootstep();

            float delay = Input.GetKey(runKey) ? runStepDelay : walkStepDelay;
            yield return new WaitForSeconds(delay);
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        footstepSource.PlayOneShot(clip);
    }
}