using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    public GameObject[] powerups;
    void Start()
    {
        Instantiate(powerups[Random.Range(0, powerups.Length)]);
    }

    
}
