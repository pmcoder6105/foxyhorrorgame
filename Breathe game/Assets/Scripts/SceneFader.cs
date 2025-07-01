using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.ComponentModel;

public class SceneFader : MonoBehaviour
{
    [Header("Fade Settings")] 
    [SerializeField]
    private GameObject fadeInObject;
    [SerializeField] private GameObject creditsCanvas;
    private static SceneFader instance;
    private static int objectLayerIndex = 0;
    private bool credits = true;
    [SerializeField] private GameObject foxyBackground;
    [SerializeField] private GameObject gameFadeIn;

    void Awake()
    {
        // Persist this manager and its Canvas across scenes
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (gameFadeIn != null)
        {
            gameFadeIn.SetActive(true);
        }
    }

    public void LoadScene(int index)
    {
        StartCoroutine(SwitchScenes(index));
    }

    public void LoadCredits()
    {
        Fade();
        StartCoroutine(CreditsInumerator());

    }

    IEnumerator CreditsInumerator()
    {
        yield return new WaitForSeconds(4f);
        
        creditsCanvas.SetActive(true);
        foxyBackground.GetComponent<TitleFlickerLogic>().canPlay = false;
    }

    void Fade()
    {
        GameObject fadeObj = Instantiate(fadeInObject);
        objectLayerIndex++;
        Debug.Log(objectLayerIndex);
        fadeObj.GetComponent<Canvas>().sortingOrder = objectLayerIndex;
        
        
        
    }

    IEnumerator SwitchScenes(int index)
    {
        // Fade out screen & fade IN loading icon
        
        Fade();
        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene(index);

        // Load the next scene
        //SceneManager.LoadScene(index);

    }
}