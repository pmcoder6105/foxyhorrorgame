using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreatheController : MonoBehaviour
{
    [Header("Breath Settings")]
    public float maxHoldTime = 10f;
    public float breathHoldDecayRate = 1f;

    private float currentHoldTime = 0f;
    private bool isHoldingBreath = false;
    [SerializeField] GameObject arms;
    
    //[SerializeField] CrossfadeAudiosource movementAudioManager;
    //[SerializeField] CrossfadeAudiosource breathingAudioManager;

    //[SerializeField] AudioClip standingStill;
    //[SerializeField] AudioClip running;
    // [SerializeField] AudioClip heartbeat;
    // [SerializeField] AudioClip exhale;
    // [SerializeField] AudioClip[] holdBreath;
    private bool isMoving = false;
    // AudioSource heartbeatSource;
    // [SerializeField] float movementVolume = 0.5f;
    // [SerializeField] float playerSoundVolume = 1f;


    /*
        Slow breathing when you stand still
        Fast breathing when you walk
        When you start holding, gasp sfx + heartbeat
        At specific milestones at Continue, add choke that gets worse (array with indexes that correspond to struggle) and increased heartbreath
        When you release, deep exhale
    */


    void Awake()
    {
        //movementAudioManager.GetComponent<AudioSource>().volume = movementVolume;
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Space) && !isHoldingBreath)
        // {
        //     StartBreathHold();
        // }

        if (Input.GetKey(KeyCode.Space))
        {

            if (!isHoldingBreath)
                StartBreathHold();

            ContinueBreathHold();
        }

        if (isHoldingBreath)
        {
            if (!Input.GetKey(KeyCode.Space))
            {
                ReleaseBreathHold();
            }
        }

        if (!isHoldingBreath)
        {
            if (!(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)) && isMoving)
            {
                //movementAudioManager.Fade(standingStill, movementVolume, true);
                isMoving = false;
            }
            else if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)) && !isMoving)
            {
                //movementAudioManager.Fade(running, movementVolume, true);
                isMoving = true;
            }
        }
    }

    

    void StartBreathHold()
    {

        arms.GetComponent<Animator>().SetBool("armUp", true);
        
        StartCoroutine(StartBreathHoldIE());
        // Trigger screen effect / monster logic here

        
        
    }

    private IEnumerator StartBreathHoldIE()
    {
        //yield return new WaitUntil(() => isHoldingBreath == false);
        //breathingAudioManager.GetComponent<AudioSource>().PlayOneShot(holdBreath[Random.Range(0, holdBreath.Length - 1)]);
        // foreach (AudioSource aS in movementAudioManager.activeSources) {
        //     if (aS != null)
        //     {
        //         movementAudioManager.FadeOut(aS, 1f);                
        //     }
        // }
        yield return new WaitForSeconds(1f);
        //breathingAudioManager.GetComponent<AudioSource>().PlayOneShot(heartbeat);
        isHoldingBreath = true;
        currentHoldTime = 0f;
        Debug.Log("Breath hold started");
    }

    void ContinueBreathHold()
    {
        if (!isHoldingBreath) return;

        currentHoldTime += Time.deltaTime * breathHoldDecayRate;

        // Screen fade or red overlay logic
        if (currentHoldTime >= maxHoldTime)
        {
            Debug.Log("Overheld breath — player dies");
            // Insert death logic here
            isHoldingBreath = false;
        }
    }

    void ReleaseBreathHold()
    {
        arms.GetComponent<Animator>().SetBool("armUp", false);
        // StartCoroutine(LerpTransform(arms.transform, arms.transform, armBottom, 0.5f));
        // StartCoroutine(LerpTransform(leftArm.transform, leftArm.transform, leftArmBottom, 0.5f));
        // StartCoroutine(LerpTransform(rightArm.transform, rightArm.transform, rightArmBottom, 0.5f));
        
        StartCoroutine(nameof(ReleaseBreathHoldIE));
        // Reset screen visuals / monster state here
        
    }

    private IEnumerator ReleaseBreathHoldIE()
    {
        //yield return new WaitUntil(() => isHoldingBreath == true);
        //breathingAudioManager.FadeOut(breathingAudioManager.GetComponent<AudioSource>(), 0.75f);
        yield return new WaitForSeconds(0.75f);
        //foreach (AudioSource aS in movementAudioManager.activeSources) {
        //    movementAudioManager.FadeIn(aS, 0.75f);
        //}
        //audioManager.FadeIn(audioManager.GetComponent<AudioSource>(), 1f);
        isHoldingBreath = false;
        currentHoldTime = 0f;
        Debug.Log("Breath hold released");
    }
}