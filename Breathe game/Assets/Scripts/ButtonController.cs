using UnityEngine;

public class ButtonController : MonoBehaviour
{

    [SerializeField] private GameObject lineHolder;
    [SerializeField] private AudioClip glitchClip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ButtonHoverEvent()
    {
        lineHolder.SetActive(true);
        GetComponent<AudioSource>().PlayOneShot(glitchClip);
    }

    public void ButtonUnhoverEvent()
    {
        lineHolder.SetActive(false);
        //GetComponent<AudioSource>().PlayOneShot(glitchClip);
    }
}
