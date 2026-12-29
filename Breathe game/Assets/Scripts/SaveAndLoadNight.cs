using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveAndLoadNight : MonoBehaviour
{

    [SerializeField] private GameObject[] stars;
    [SerializeField] private GameObject[] cranks;
    
    void Start()
    {
        int night = LoadNightProgress();
        ApplyNightDifficulty(night);
    }

    void ApplyNightDifficulty(int night)
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            for (int i = 0; i < LoadNightProgress()-1; i++)
            {
                stars[i].SetActive(true);
            }
        }// title
        else if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            foreach (GameObject crank in cranks)
            {
                crank.GetComponent<CrankController>().passiveDecayRate += (LoadNightProgress()-1) * 0.0025f;
            }
            GameObject.Find("FoxyAI").gameObject.GetComponent<FoxyController>().foxyWalkSpeed +=
                (LoadNightProgress()-1) * 1f;
        }
    }

    void CompleteNight()
    {
        int currentNight = LoadNightProgress();
        if (currentNight < 3) {SaveNightProgress(currentNight + 1);}
        
        
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SaveNightProgress(int currentNight)
    {
        PlayerPrefs.SetInt("Night", currentNight);
        PlayerPrefs.Save();
    }

    public int LoadNightProgress()
    {
        return PlayerPrefs.GetInt("Night", 1); // default to Night 1
       
    }
    
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Night");
    }
    
    
}
