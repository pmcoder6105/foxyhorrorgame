using UnityEngine;

public class LowPowerModeSequence : MonoBehaviour
{
    [SerializeField] private AudioClip lowPowerModeSFX;
    [SerializeField] private AudioClip laugh;
    public GameObject foxyVisuals;
    public BoxCollider foxyVisualsCollider;
    public AudioSource foxySource;
    public FoxyController foxyAI;
    public GameObject ambienceDepth;
    public GameObject[] cranks = new GameObject[4];


    public void PowerDown()
    {
        GetComponent<AudioSource>().PlayOneShot(lowPowerModeSFX);
        Destroy(foxyVisuals);
        Destroy(foxyVisualsCollider);
        Destroy(foxySource);
        ambienceDepth.GetComponent<AudioSource>().Stop();
        Destroy(ambienceDepth);
        foreach(GameObject c in cranks) Destroy(c);
    }

    public void Laugh()
    {
        GetComponent<AudioSource>().PlayOneShot(laugh);
    }

    public void Jumpscare()
    {
        //jumpscareObject.SetActive(true);
        foxyAI.Jumpscare();
    }
}
