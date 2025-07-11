using System;
using UnityEngine;

public class FoxyProximityDetection : MonoBehaviour
{
    
    private FoxyController foxyController;

    private void Awake()
    {
        foxyController = transform.parent.GetComponent<FoxyController>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!foxyController.playerInsideProximity)
            {
                foxyController.playerInsideProximity = true;
                //playerEffects?.StartCameraShake(); // Hook to your modular cam shake
                Debug.Log("Player entered Foxy's proximity — start tension FX");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (foxyController.playerInsideProximity)
            {
                foxyController.playerInsideProximity = false;
                //playerEffects?.StopCameraShake(); // Hook to stop
                Debug.Log("Player left Foxy's proximity — stop tension FX");
            }
        }
        
        
    }
}
