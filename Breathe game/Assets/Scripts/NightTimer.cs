using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NightTimer : MonoBehaviour
{
    public TMP_Text timeText; // UI Text element to display time
    public float nightDuration = 360f; // 6 minutes = 360 seconds
    private float timer = 0f;

    private int currentHour = 12;

    [SerializeField] private GameObject winObject;

    void Update()
    {
        timer += Time.deltaTime;

        // Each in-game hour is 60 real seconds
        int hourProgress = Mathf.FloorToInt(timer / 60f);
        currentHour = 12 + hourProgress;

        if (currentHour > 12 && currentHour < 24)
            currentHour -= 12;

        if (hourProgress >= 6)
        {
            timeText.text = "6 AM";
            winObject.SetActive(true);
            enabled = false;
            return;
        }

        timeText.text = currentHour + " AM";
    }
}