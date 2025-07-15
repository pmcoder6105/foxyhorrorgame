using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbiencePlayer : MonoBehaviour
{
    [Header("Ambience Settings")]
    public AudioClip[] ambienceClips;
    public float minDelay = 20f; // Minimum seconds between sounds
    public float maxDelay = 40f; // Maximum seconds between sounds

    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.loop = false; // These should play once, then pick a new one
        StartCoroutine(PlayAmbienceLoop());
    }

    IEnumerator PlayAmbienceLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            if (ambienceClips.Length > 0)
            {
                AudioClip clip = ambienceClips[Random.Range(0, ambienceClips.Length)];
                source.PlayOneShot(clip);
            }
        }
    }
}