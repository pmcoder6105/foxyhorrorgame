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
    [SerializeField] GameObject leftArm;
    [SerializeField] GameObject rightArm;
    [SerializeField] AudioClip[] firstGasp;
    [SerializeField] AudioClip[] breatheLoop;
    [SerializeField] AudioClip[] choke;
    AudioSource aS;
    [SerializeField] Transform armBottom, armTop, leftArmBottom, leftArmTop, rightArmBottom, rightArmTop;

    void Start()
    {
        aS = this.GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartBreathHold();
        }

        if (Input.GetKey(KeyCode.Space))
        {
            ContinueBreathHold();
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            ReleaseBreathHold();
        }
    }

    public IEnumerator LerpTransform(Transform target, Transform from, Transform to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            target.position = Vector3.Lerp(from.position, to.position, t);
            target.rotation = Quaternion.Slerp(from.rotation, to.rotation, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure final position/rotation is exact
        target.position = to.position;
        target.rotation = to.rotation;
    }

    void StartBreathHold()
    {
        arms.GetComponent<Animator>().SetBool("armUp", true);
        // StartCoroutine(LerpTransform(arms.transform, arms.transform, armTop, 0.5f));
        // StartCoroutine(LerpTransform(leftArm.transform, leftArm.transform, leftArmTop, 0.5f));
        // StartCoroutine(LerpTransform(rightArm.transform, rightArm.transform, rightArmTop, 0.5f));
        StartCoroutine(nameof(StartBreathHoldIE));
        // Trigger screen effect / monster logic here

        
        
    }

    private IEnumerator StartBreathHoldIE()
    {
        yield return new WaitUntil(() => isHoldingBreath == false);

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
        yield return new WaitUntil(() => isHoldingBreath == true);
        yield return new WaitForSeconds(1f);
        isHoldingBreath = false;
        currentHoldTime = 0f;
        Debug.Log("Breath hold released");
    }
}