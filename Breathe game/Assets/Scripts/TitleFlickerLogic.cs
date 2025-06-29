using UnityEngine;

public class TitleFlickerLogic : MonoBehaviour
{

    //This is for the sound effect logic
    AudioSource aS;
    [SerializeField] AudioClip[] aCs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        aS.PlayOneShot(aCs[Random.Range(0, aCs.Length - 1)]);
    }
}
