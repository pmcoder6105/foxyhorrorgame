using System.Collections;
using UnityEngine;
using UnityEngine.AI;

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
    public bool lockedFromCranks = false;
    public bool playerInsideCone = false;
    public bool playerInsideProximity = false;

    [Header("Safe Room")]
    public bool canEnterSafeRoom = false;

    // Hook for camera shake/effects
    //public PlayerEffectsManager playerEffects;
    
    //[SerializeField] private AudioClip[] stompSFX;
    [SerializeField] private Animator animator;
    [SerializeField] private FieldOfView fov;

    [SerializeField] private AudioClip scream;
    
    public bool isChasing = false;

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
                LockOn(false);
            }
        }
        else
        {
            agent.SetDestination(player.position);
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

        agent.destination = patrolPoints[currentPatrolIndex].position;

        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void ChasePlayer()
    {
        isChasing = true;
        
        StartCoroutine(PlayScream());
        agent.speed = 17.5f;
        animator.SetBool("isChasing", true);
    }

    public void LockOn(bool fromCranks)
    {
        isLockedOn = true;
        lockedFromCranks = fromCranks;

        if (fromCranks)
        {
            canEnterSafeRoom = true;  // Crank override: safe room useless
        }
        else
        {
            canEnterSafeRoom = false; // Player can still hide
            
            
        }

        Debug.Log($"Foxy is locked on! Cranks? {lockedFromCranks}");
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
        LockOn(fromCranks: true);
    }

    public void PlayerEnteredSafeRoom()
    {
        if (!lockedFromCranks && isLockedOn)
        {
            Debug.Log("Player reached safe room in time. Foxy gives up.");
            isLockedOn = false;
            GoToNextPatrolPoint();
        }
    }

    
}