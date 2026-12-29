using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] SaveAndLoadNight saveData;
    [SerializeField] SceneFader sceneFader;
    
    

    // Update is called once per frame
    void Update()
    {
        CheckDeleteKeyHold();
    }

    public void LoadScene(int scene)
    {
        if (PlayerPrefs.GetInt("Credits", 0) == 0)
        {
            sceneFader.LoadCredits();
            saveData.ResetProgress();
            PlayerPrefs.SetInt("Credits", 1);
        }
        else
        {
            sceneFader.LoadScene(scene);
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
    
    private float deleteKeyHoldTime = 0f;
    public float requiredHoldTime = 5f;
    [SerializeField] private TMP_Text deleteText;

    void CheckDeleteKeyHold()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
        {
            if (Input.GetKey(KeyCode.Delete))
            {
                deleteKeyHoldTime += Time.deltaTime;

                if (deleteKeyHoldTime >= requiredHoldTime)
                {
                    Debug.Log("Delete key held for 5 seconds. Trigger your logic here.");
                    deleteKeyHoldTime = 0f;
                    PlayerPrefs.DeleteAll();
                    deleteText.text += "...";
                    StartCoroutine(nameof(ResetDeleteText));
                }
            }
            else
            {
                deleteKeyHoldTime = 0f;
            }
        }
    }

    private IEnumerator ResetDeleteText()
    {
        yield return new WaitForSeconds(3f);
        deleteText.text = deleteText.text.Substring(0,  deleteText.text.Length - 3);
    }
}
