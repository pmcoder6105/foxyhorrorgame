using UnityEngine;

public class FOVDetector : MonoBehaviour
{
    [Header("FOV Settings")]
    public float viewRadius = 10f;      // How far the enemy can see
    [Range(0, 360)]
    public float viewAngle = 90f;       // Cone angle

    [Header("References")]
    public Transform player;            // Player transform
    public LayerMask targetMask;        // Layer for player
    public LayerMask obstructionMask;   // Layer for walls/obstacles

    [Header("Debug")]
    public bool playerInSight;

    void Update()
    {
        DetectPlayer();
    }

    void DetectPlayer()
    {
        // Direction from this object to the player
        Vector3 dirToPlayer = player.position - transform.position;
        float distanceToPlayer = dirToPlayer.magnitude;

        // If player is within view radius
        if (distanceToPlayer < viewRadius)
        {
            // Get normalized direction and check angle
            Vector3 dirToPlayerNormalized = dirToPlayer.normalized;
            float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayerNormalized);

            if (angleToPlayer < viewAngle / 2)
            {
                // If no wall is blocking view, detect player
                if (!Physics.Raycast(transform.position, dirToPlayerNormalized, distanceToPlayer, obstructionMask))
                {
                    playerInSight = true;
                    Debug.Log("Player detected!");
                    return;
                }
            }
        }

        playerInSight = false;
    }

    // Draw FOV in Scene View
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 forward = transform.forward;
        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2, 0) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2, 0) * forward;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * viewRadius);

        if (playerInSight && player != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
}