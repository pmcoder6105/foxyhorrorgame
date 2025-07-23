using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class CrankController : MonoBehaviour
{
    [Range(0f, 1f)] public float fillAmount = 1f;
    public float rewindAmount = 0.1f;
    public float rewindInterval = 1f;

    public float passiveDecayRate = 0.01f;
    public Action<float> OnFillUpdated;

    public GameObject steam1;
    public GameObject steam2;
    public GameObject steam3;

    private Coroutine rewindRoutine;
    [SerializeField] private Image crankFill;
    [SerializeField] private AudioClip crankSFX;
    
    private float rewindCooldown = 1f; // Cooldown in seconds
    private float lastRewindTime = -Mathf.Infinity;

    [SerializeField] private GameObject lowPowerMode;
    bool isLowPowerMode = false;
    
    void Start()
    {
        StartCoroutine(PassiveDecay());
    }

    void Update()
    {
        fillAmount = Mathf.Clamp01(fillAmount);
        crankFill.fillAmount = fillAmount;
        UpdateSteamEffects();

        if (fillAmount <= 0.05 && isLowPowerMode == false)
        {
            lowPowerMode.SetActive(true);
            isLowPowerMode = true;
        }
    }

    private IEnumerator PassiveDecay()
    {
        while (true)
        {
            if (fillAmount > 0f)
            {
                fillAmount -= passiveDecayRate * Time.deltaTime;
                OnFillUpdated?.Invoke(fillAmount);
            }

            yield return null;
        }
    }

    public void StartRewind()
    {
        if (Time.time - lastRewindTime < rewindCooldown) return;

        lastRewindTime = Time.time;
        
        if (rewindRoutine == null)
        {
            rewindRoutine = StartCoroutine(RewindCrank());
        }
    }

    public void StopRewind()
    {
        if (rewindRoutine != null)
        {
            StopCoroutine(rewindRoutine);
            rewindRoutine = null;
        }
    }

    private IEnumerator RewindCrank()
    {
        while (fillAmount < 1f)
        {
            fillAmount = Mathf.Min(1f, fillAmount + rewindAmount);
            OnFillUpdated?.Invoke(fillAmount);
            GetComponent<AudioSource>().PlayOneShot(crankSFX);
            yield return new WaitForSeconds(rewindInterval);
        }

        rewindRoutine = null;
    }

    private void UpdateSteamEffects()
    {
        if (steam1 != null) steam1.SetActive(fillAmount <= 0.75f);
        if (steam2 != null) steam2.SetActive(fillAmount <= 0.5f);
        if (steam3 != null) steam3.SetActive(fillAmount <= 0.25f);
    }
}