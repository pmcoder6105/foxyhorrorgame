using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] SaveAndLoadNight saveData;
    [SerializeField] SceneFader sceneFader;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadScene(int scene)
    {
        if (saveData.LoadNightProgress() == 1 && SceneManager.GetActiveScene().buildIndex == 0)
        {
            sceneFader.LoadCredits();
            saveData.ResetProgress();
        }
        else
        {
            sceneFader.LoadScene(scene);
            //SceneManager.LoadScene(scene);
        }
        
        
    }

    public void OverrideLoadScene(int scene)
    {
        sceneFader.LoadScene(scene);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
