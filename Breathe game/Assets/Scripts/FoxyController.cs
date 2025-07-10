using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class FoxyController : MonoBehaviour
{
    [Header("References")]
    public Transform[] patrolPoints;
    public Transform player;
    public NavMeshAgent agent;

    [Header("Behavior Settings")]
    public float noticeDistance = 8f;
    public LayerMask obstructionMask;

    private int currentPatrolIndex = 0;
    private bool isLockedOn = false;
    private bool lockedFromCranks = false;
    public bool canEnterSafeRoom = false;

    [SerializeField] private AudioClip[] stompSFX;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        GoToNextPatrolPoint();
    }

    public void Stomp()
    {
        GetComponent<AudioSource>().PlayOneShot(stompSFX[Random.Range(0, stompSFX.Length)]);
    }

    void Update()
    {
        if (!isLockedOn)
        {
            Patrol();

            CheckLineOfSight();
        }
        else
        {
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

    void CheckLineOfSight()
    {
        Vector3 dirToPlayer = player.position - transform.position;
        float distToPlayer = dirToPlayer.magnitude;

        if (distToPlayer <= noticeDistance)
        {
            if (!Physics.Raycast(transform.position, dirToPlayer.normalized, distToPlayer, obstructionMask))
            {
                Debug.Log("Foxy has clear line of sight! Locking on.");
                LockOn(fromCranks: false);
            }
        }
    }

    void ChasePlayer()
    {
        agent.destination = player.position;
    }

    public void LockOn(bool fromCranks)
    {
        isLockedOn = true;
        lockedFromCranks = fromCranks;

        if (fromCranks)
        {
            canEnterSafeRoom = true;  // Cranks override safe room
        }
        else
        {
            canEnterSafeRoom = false; // Sighted player can still hide
        }

        Debug.Log($"Foxy locked on! Cranks? {lockedFromCranks}");
    }

    public void OnCranksLeftLoose()
    {
        Debug.Log("Cranks left loose — Foxy overrides safe room!");
        LockOn(fromCranks: true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SafeRoomDoor"))
        {
            if (lockedFromCranks)
            {
                Debug.Log("Foxy breaks into safe room! No escape.");
                // Allowed to enter
            }
            else if (!canEnterSafeRoom)
            {
                agent.isStopped = true;
                Debug.Log("Foxy won't enter safe room — player is safe for now.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SafeRoomDoor"))
        {
            agent.isStopped = false;
        }
    }
}