using UnityEngine;
using EasyPeasyFirstPersonController;

public class DestroyCurrentCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void DestroyCurrentCameraFunction()
    {
        GameObject.Find("FirstPersonController").GetComponent<FirstPersonController>().SetCursorVisibility(false);
        GameObject.Find("FirstPersonController").GetComponent<CursorController>().cursors.SetActive(true);
        GameObject.Find("FirstPersonController").GetComponent<CursorController>().SetLook(true);
        GameObject.Find("FirstPersonController").GetComponent<CursorController>().isLooking = false;
        //GameObject.Find("FirstPersonController").GetComponent<CursorController>().showInteractText = (true);
        GameObject.Find("Canvas").gameObject.transform.GetChild(0).gameObject.SetActive(true);
        Destroy(transform.root.gameObject);
    }
}
