using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorSurveillance
{
    public class UIMainMenu : MonoBehaviour
    {
        public void OnStartGame(SceneReference startLevel) 
        {
            SceneManager.LoadScene(startLevel.Name);
        }

        public void OnQuit() 
        {
            Application.Quit();
        }

    }
}