using EasyPeasyFirstPersonController;
using UnityEngine;

public class WinLogic : MonoBehaviour
{

    [SerializeField] private GameObject foxy;
    [SerializeField] private GameObject[] cranks;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject cursors;
    [SerializeField] private FirstPersonController player;
    
    
    void Start()
    {
        Win();
    }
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
