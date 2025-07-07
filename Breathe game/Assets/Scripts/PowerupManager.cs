using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    public GameObject[] powerups;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(powerups[Random.Range(0, powerups.Length)]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
