using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossfadeAudiosource : MonoBehaviour
{

    public List<AudioSource> activeSources = new List<AudioSource>();

    void Awake()
    {
        activeSources.Add(GetComponent<AudioSource>());
    }

    public void Fade(AudioClip clip, float volume, bool loop)
    {
        StartCoroutine(FadeIt(clip, volume, loop));
    }
    IEnumerator FadeIt(AudioClip clip, float volume, bool loop)
    {

        ///Add new audiosource and set it to all parameters of original audiosource
        AudioSource fadeOutSource = gameObject.AddComponent<AudioSource>();
        activeSources.Add(fadeOutSource);
        fadeOutSource.clip = GetComponent<AudioSource>().clip;
        fadeOutSource.time = GetComponent<AudioSource>().time;
        fadeOutSource.volume = GetComponent<AudioSource>().volume;
        fadeOutSource.loop = loop;
        fadeOutSource.outputAudioMixerGroup = GetComponent<AudioSource>().outputAudioMixerGroup;

        //make it start playing
        fadeOutSource.Play();

        //set original audiosource volume and clip
        GetComponent<AudioSource>().volume = 0f;
        GetComponent<AudioSource>().clip = clip;
        float t = 0;
        float v = fadeOutSource.volume;
        GetComponent<AudioSource>().Play();

        //begin fading in original audiosource with new clip as we fade out new audiosource with old clip
        while (t < 0.98f)
        {
            t = Mathf.Lerp(t, 7f, Time.deltaTime * 0.2f);
            fadeOutSource.volume = Mathf.Lerp(v, 0f, t);
            GetComponent<AudioSource>().volume = Mathf.Lerp(0f, volume, t);
            yield return null;
        }
        GetComponent<AudioSource>().volume = volume;
        //destroy the fading audiosource
        activeSources.Remove(fadeOutSource);
        Destroy(fadeOutSource);
        yield break;
    }

    public void FadeOut(AudioSource aS, float fadeTime)
    {
        StartCoroutine(FadeOutIE(aS, fadeTime));
    }

    public static IEnumerator FadeOutIE(AudioSource audioSource, float FadeTime)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / FadeTime;

            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }
    public void FadeIn(AudioSource aS, float fadeTime)
    {
        StartCoroutine(FadeInIE(aS, fadeTime));
    }
 
    public static IEnumerator FadeInIE(AudioSource audioSource, float FadeTime)
    {
        float startVolume = 0.2f;

        audioSource.volume = 0;
        audioSource.Play();

        while (audioSource.volume < 1.0f)
        {
            audioSource.volume += startVolume * Time.deltaTime / FadeTime;

            yield return null;
        }

        audioSource.volume = 0.5f;
    }
}