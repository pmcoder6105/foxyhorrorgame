using UnityEngine;
using System.Collections;

public class TypewriterEffect : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip loopClip;
    public float loopDuration = 2f;

    public void PlayLoop()
    {
        if (audioSource != null && loopClip != null)
        {
            audioSource.clip = loopClip;
            audioSource.loop = true;
            audioSource.Play();
            StartCoroutine(StopLoopAfterDuration(loopDuration));
        }
    }

    private IEnumerator StopLoopAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            audioSource.loop = false;
        }
    }
}