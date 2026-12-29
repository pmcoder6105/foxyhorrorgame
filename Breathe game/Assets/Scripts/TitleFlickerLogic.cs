using UnityEngine;

public class TitleFlickerLogic : MonoBehaviour
{

    //This is for the sound effect logic
    AudioSource aS;

    public bool canPlay = true;
    [SerializeField] AudioClip[] aCs;

    
    void Start()
    {
        aS = this.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void FlickerSFX()
    {
        if (canPlay)
            aS.PlayOneShot(aCs[Random.Range(0, aCs.Length - 1)]);
    }
}
