using UnityEngine;

public class LowPowerModeSequence : MonoBehaviour
{
    [SerializeField] private AudioClip lowPowerModeSFX;
    [SerializeField] private AudioClip laugh;
    //[SerializeField] private GameObject jumpscareObject;
    public GameObject foxyVisuals;
    public BoxCollider foxyVisualsCollider;
    public AudioSource foxySource;
    public FoxyController foxyAI;
    public GameObject ambienceDepth;
    public GameObject[] cranks = new GameObject[4];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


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
