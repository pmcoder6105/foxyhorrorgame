using UnityEngine;

public class CursorController : MonoBehaviour
{
    [Header("Raycast Settings")]
    public Camera playerCamera;
    public float interactDistance = 3f;
    public LayerMask interactableLayer;

    [Header("Debug")]
    public bool showDebugRay = true;

    [Header("UI")]
    public GameObject interactionPrompt; // Optional UI prompt to enable
    public GameObject normalCursor; 

    private RaycastHit hitInfo;
    
    void Awake()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (showDebugRay)
        {
            Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.green);
        }

        if (Physics.Raycast(ray, out hitInfo, interactDistance, interactableLayer))
        {
            
            
            // Does the hit object have the Interactable tag?
            if (hitInfo.collider.CompareTag("Interactable"))
            {
                Debug.Log("Hit object: " + hitInfo.collider.name);
                // Show prompt
                interactionPrompt.SetActive(true);
                normalCursor.SetActive(false);

                // Example input check for interacting
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log($"Interacted with: {hitInfo.collider.gameObject.name}");
                    // Call your custom interaction logic here
                    // Example: hitInfo.collider.gameObject.SendMessage("YourMethodName");
                }

                return;
            }
        }

        // No valid interactable found, hide prompt
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
            normalCursor.SetActive(true);
        }
    }
}