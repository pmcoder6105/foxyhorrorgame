using UnityEngine;

public class FoxySoundManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    [SerializeField] private AudioClip[] stompSFX;

    private int footstepIndex = 0;

    public void Stomp()
    {
        GetComponent<AudioSource>().PlayOneShot(stompSFX[footstepIndex]);
        footstepIndex++;
        if  (footstepIndex >= stompSFX.Length)
        {
            footstepIndex = 0;
        }
    }
}
