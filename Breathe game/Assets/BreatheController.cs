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
    private bool isMoving = false;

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
        if (Input.GetKey(KeyCode.Space))
        {

            if (!isHoldingBreath)
                StartCoroutine(StartBreathHoldIE());


            ContinueBreathHold();
        }

        if (isHoldingBreath)
        {
            if (!Input.GetKey(KeyCode.Space))
                StartCoroutine(nameof(ReleaseBreathHoldIE));
        }
    }

    private IEnumerator StartBreathHoldIE()
    {
        arms.GetComponent<Animator>().SetBool("armUp", true);
        yield return new WaitForSeconds(1f);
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

    private IEnumerator ReleaseBreathHoldIE()
    {
        arms.GetComponent<Animator>().SetBool("armUp", false);
        yield return new WaitForSeconds(0.75f);
        isHoldingBreath = false;
        currentHoldTime = 0f;
        Debug.Log("Breath hold released");
    }
}