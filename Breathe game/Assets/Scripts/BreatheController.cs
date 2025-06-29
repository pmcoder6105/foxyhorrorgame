using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyPeasyFirstPersonController;

public class BreatheController : MonoBehaviour
{
    [Header("Breath Settings")]
    public float maxHoldTime = 10f;
    public float breathHoldDecayRate = 1f;


    [Header("References")] 
    [SerializeField]
    private GameObject arms;
    [SerializeField] 
    private PlayerAudioManager audioManager;
    [SerializeField] private CharacterController controller;
    [SerializeField] private FirstPersonController fpsController;
    
    private float currentHoldTime = 0f;
    private bool isHoldingBreath = false;
    private bool hasGasped = false;

    void Update()
    {        
        if (Input.GetKey(KeyCode.Space))
        {

            if (!isHoldingBreath)
                StartCoroutine(StartBreathHoldIE());


            ContinueBreathHold();
        }

        if (!Input.GetKey(KeyCode.Space) && isHoldingBreath)
            StartCoroutine(nameof(ReleaseBreathHoldIE));

        if (!isHoldingBreath)
        {
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
            float speed = horizontalVelocity.magnitude;

            if (fpsController.isSprinting)
            {
                SetMovementState(PlayerAudioManager.MovementState.Running);
            }
            else if (speed > 0.1f)
            {
                SetMovementState(PlayerAudioManager.MovementState.Walking);
            }
            else
            {
                SetMovementState(PlayerAudioManager.MovementState.Idle);
            }
        }
    }

    private IEnumerator StartBreathHoldIE()
    {
        arms.GetComponent<Animator>().SetBool("armUp", true);
        yield return new WaitForSeconds(1f);
        isHoldingBreath = true;
        currentHoldTime = 0f;
        hasGasped = true;
        audioManager.StartBreathHold();
        Debug.Log("Breath hold started");
    }

    void ContinueBreathHold()
    {
        if (!isHoldingBreath) return;

        currentHoldTime += Time.deltaTime * breathHoldDecayRate;
        audioManager.UpdateBreathHoldIntensity(currentHoldTime / maxHoldTime);

        // Screen fade or red overlay logic
        if (currentHoldTime >= maxHoldTime)
        {
            Debug.Log("Overheld breath — player dies");
            // Insert death logic here
            isHoldingBreath = false;
        }
    }

    private IEnumerator ReleaseBreathHoldIE()
    {
        arms.GetComponent<Animator>().SetBool("armUp", false);
        yield return new WaitForSeconds(0.75f);
        isHoldingBreath = false;
        currentHoldTime = 0f;
        audioManager.StopBreathHold();
        Debug.Log("Breath hold released");
    }

    public void SetMovementState(PlayerAudioManager.MovementState state)
    {
        if (!isHoldingBreath)
            audioManager.SetMovementState(state);
    }
}