using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorSurveillance
{
    [CreateAssetMenu(fileName = "Scene Reference", menuName = "Horror Surveillance/Scene Reference")]
    public class SceneReference : ScriptableObject
    {
        public string Name;

        public bool IsLoaded()
        {
            for (int i = 0; i < SceneManager.sceneCount; ++i)
            {
                if (SceneManager.GetSceneAt(i).name == Name)
                    return true;
            }

            return false;
        }
    }
}