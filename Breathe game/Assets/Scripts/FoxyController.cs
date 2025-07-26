using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using EasyPeasyFirstPersonController;

public class FoxyController : MonoBehaviour
{
    [Header("References")]
    public Transform[] patrolPoints;
    public Transform player;
    public NavMeshAgent agent;

    [Header("Detection Settings")]
    //public float proximityRadius = 10f;
    //public LayerMask obstructionMask;

    [Header("State")]
    public int currentPatrolIndex = 0;
    public bool isLockedOn = false;
    //public bool lockedFromCranks = false;
    public bool playerInsideCone = false;
    public bool playerInsideProximity = false;

    // Hook for camera shake/effects
    //public PlayerEffectsManager playerEffects;
    
    //[SerializeField] private AudioClip[] stompSFX;
    [SerializeField] private Animator animator;
    [SerializeField] private FieldOfView fov;

    [SerializeField] private AudioClip scream;
    
    
    public bool isChasing = false;
    [SerializeField] private GameObject jumpscareObject;
    [SerializeField] private CanvasGroup glitchVFX;

    public float foxyWalkSpeed = 3.5f;
    //public float foxyRunSpeed = 17.5f;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (!isLockedOn)
        {
            Patrol();
            if (playerInsideProximity && fov.canSeePlayer)
            {
                LockOn();
            }
        }
        else
        {
            if (player != null)
            {
                agent.SetDestination(player.position);
            }
            
            if (agent.pathStatus == NavMeshPathStatus.PathPartial || agent.pathStatus == NavMeshPathStatus.PathInvalid)
            {
                Debug.Log("Player is no longer accessible — stopping chase.");
                StopChase();
            }
            
            if (!isChasing)
                ChasePlayer();
        }
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPatrolPoint();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        int nextIndex = currentPatrolIndex;

        // Keep trying until we get a different index
        while (nextIndex == currentPatrolIndex && patrolPoints.Length > 1)
        {
            nextIndex = UnityEngine.Random.Range(0, patrolPoints.Length);
        }

        currentPatrolIndex = nextIndex;
        agent.destination = patrolPoints[currentPatrolIndex].position;
    }

    void ChasePlayer()
    {
        isChasing = true;
        
        StartCoroutine(PlayScream());
        agent.speed = 17.5f;
        animator.SetBool("isChasing", true);
        
        
    }

    public void StopChase()
    {
        agent.speed = 3.5f;
        animator.SetBool("isChasing", false);
        isChasing = false;
        isLockedOn = false;
        PlayerEnteredSafeRoom();
    }

    public void LockOn()
    {
        isLockedOn = true;
    }

    IEnumerator PlayScream()
    {
        AudioSource aS = this.gameObject.AddComponent<AudioSource>();
        aS.spatialBlend = 1;
        aS.dopplerLevel = 3;
        aS.minDistance = 1;
        aS.maxDistance = 30;
        aS.rolloffMode = AudioRolloffMode.Linear;
        aS.PlayOneShot(scream);
        yield return new WaitForSeconds(5f);
        Destroy(aS);
    }

    public void OnCranksLeftLoose()
    {
        Debug.Log("Cranks left loose! Foxy overrides safe room.");
        LockOn();
    }

    public void PlayerEnteredSafeRoom()
    {
        if (isLockedOn)
        {
            Debug.Log("Player reached safe room in time. Foxy gives up.");
            isLockedOn = false;
            GoToNextPatrolPoint();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name == "ControlRoomDoor")
        {
            Jumpscare();
        }
    }

    public void Jumpscare()
    {
        jumpscareObject.SetActive(true);
        player.gameObject.GetComponent<FirstPersonController>().SetCursorVisibility(true);
        Destroy(player.GetComponent<CursorController>().currentCamera);
        Destroy(player.GetComponent<CursorController>().cursors);
        //jumpscareObject.SetActive(true);
        Destroy(player.gameObject);

        StartCoroutine(nameof(GlitchTrigger));
    }

    public IEnumerator GlitchTrigger()
    {
        yield return new WaitForSeconds(1f);
        
        glitchVFX.gameObject.SetActive(true);
        
    }
}