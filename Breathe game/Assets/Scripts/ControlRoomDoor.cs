using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ControlRoomDoor : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private AudioClip doorInteract;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("Open", true);
            GetComponent<AudioSource>().PlayOneShot(doorInteract);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("Open", false);
            GetComponent<AudioSource>().PlayOneShot(doorInteract);
            
        }
    }
}