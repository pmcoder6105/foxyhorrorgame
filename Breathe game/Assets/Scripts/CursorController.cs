using System;
using TMPro;
using UnityEngine;
using System.Collections;
using EasyPeasyFirstPersonController;
using UnityEngine.Rendering;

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
    [SerializeField] private TMP_Text interactiveText;

    [SerializeField] private GameObject cameraItem;
    [SerializeField] public GameObject currentCamera;
    public bool showInteractText = true;
    [SerializeField] public GameObject cursors;
    private bool isCranking = false;
    CrankController currentCrank;

    [SerializeField] private AudioClip pillsSFX;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private AudioClip paperRustle;

    [SerializeField] private GameObject pauseMenu;

    public bool hasSeenInfo = false;
    [SerializeField] private GameObject infoObject;

    public bool isLooking = false;
    
    void Awake()
    {
        
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    private void Start()
    {
        GetComponent<FirstPersonController>().SetCursorVisibility(false);
    }

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (showDebugRay)
        {
            Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.green);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //toggle on mouse
            //toggle on pause

            if (isLooking)
                return;
            
            GetComponent<FirstPersonController>().SetCursorVisibility(true);
            GetComponent<FirstPersonController>().isLook = false;
            pauseMenu.SetActive(true);
        }

        if (Physics.Raycast(ray, out hitInfo, interactDistance, interactableLayer))
        {
            interactionPrompt.SetActive(true);
            normalCursor.SetActive(false);
            
            // Does the hit object have the Interactable tag?
            if (hitInfo.collider.CompareTag("Interactable"))
            {
                Debug.Log("Hit object: " + hitInfo.collider.name);
                // Show prompt
                //TMP_Text interactiveText = interactionPrompt.GetComponent<Transform>().GetChild(2).gameObject.GetComponent<TMP_Text>();
                if (hitInfo.collider.name == "Personal Computer")
                {
                    interactiveText.text = "Cameras";
                    
                    if (Input.GetKeyDown(KeyCode.E) && currentCamera == null)
                    {
                        SetCameraLogic();
                        GetComponent<FirstPersonController>().isLook = false;
                        //interactionPrompt.SetActive(false);
                        //showInteractText = false;
                        cursors.SetActive(false);
                        isLooking = true;
                    }
                } else if (hitInfo.collider.name == "PillsTube")
                {
                    interactiveText.text = "Amphetamine";
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        Destroy(hitInfo.collider.gameObject);
                        GetComponent<FirstPersonController>().walkSpeed = 5;
                        GetComponent<FirstPersonController>().sprintSpeed = 7;
                        GetComponent<AudioSource>().PlayOneShot(pillsSFX);
                        StartCoroutine(nameof(ResetSpeed));
                    }
                } 
                else if (hitInfo.collider.name.Contains("Crank"))
                {
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        hitInfo.collider.GetComponent<CrankController>().StartRewind();
                        isCranking = true;
                        currentCrank = hitInfo.collider.GetComponent<CrankController>();
                    } else if (Input.GetKeyUp(KeyCode.E))
                    {
                        hitInfo.collider.GetComponent<CrankController>().StopRewind();
                        isCranking = false;
                        currentCrank = null;
                    }
                    interactiveText.text = "Crank";
                    
                }
                else if (hitInfo.collider.name == "InfoPanel")
                {
                    interactiveText.text = "Info";
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        
                        //Show info panel
                        GetComponent<FirstPersonController>().isLook = false;
                        isLooking = true;
                        infoPanel.SetActive(true);
                        hasSeenInfo = true;
                        GetComponent<AudioSource>().PlayOneShot(paperRustle);
                        GetComponent<FirstPersonController>().SetCursorVisibility(true);
                    }
                }

                

                return;
            }
            else
            {
                //if (isCranking)
                //{
                //    isCranking = false;
                //    currentCrank.StopRewind();
                //    currentCrank = null;
                //}
            }
        }

        // No valid interactable found, hide prompt
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
            normalCursor.SetActive(true);
            //GetComponent<FirstPersonController>().isLook = true;
            if (hasSeenInfo)
            {
                Destroy(infoObject);
                isCranking = false;
            }
            if (isCranking)
            {
                isCranking = false;
                currentCrank.StopRewind();
                currentCrank = null;
            }
        }
    }

    public void SetCameraLogic()
    {
        GameObject obj = Instantiate(cameraItem);
        GetComponent<FirstPersonController>().SetCursorVisibility(true);
        currentCamera = obj;
    }

    private IEnumerator ResetSpeed()
    {
        yield return new WaitForSeconds(10f);
        GetComponent<FirstPersonController>().walkSpeed = 3;
        gameObject.GetComponent<FirstPersonController>().sprintSpeed = 5;
    }

    public void SetLook(bool canLook)
    {
        GetComponent<FirstPersonController>().isLook = canLook;
    }

    public void SetIsLooking(bool boolValue)
    {
        isLooking = boolValue;
    }
}