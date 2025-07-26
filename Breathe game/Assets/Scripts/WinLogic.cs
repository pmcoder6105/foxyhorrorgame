using EasyPeasyFirstPersonController;
using UnityEngine;

public class WinLogic : MonoBehaviour
{

    [SerializeField] private GameObject foxy;
    [SerializeField] private GameObject[] cranks;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject cursors;
    [SerializeField] private FirstPersonController player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Win();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    
    //delete foxy
    //delete cranks
    //delete infopanel
    //delete cursors


    public void Win()
    {
        Destroy(foxy);
        Destroy(infoPanel);
        Destroy(cursors);
        foreach (GameObject c in cranks)
        {
            Destroy(c);
        }
        player.SetCursorVisibility(true);
    }
}
