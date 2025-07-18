using UnityEngine;
using UnityEngine.UI;

namespace HorrorSurveillance
{
    
    public class UICameraSelector : MonoBehaviour
    {
        public Button ReturnToHubButton;

        public virtual void Initialize(CameraSwitcher switcher)
        {
            switcher.OnReturnedToHub.AddListener(OnReturnedToHub);
            switcher.OnCameraSelected.AddListener(OnCameraSelected);

            if (ReturnToHubButton)
            {
                ReturnToHubButton.onClick.AddListener(() =>
                {
                    switcher.ReturnToHub();
                });
                ReturnToHubButton.gameObject.SetActive(false);
            }
        }

        protected virtual void OnReturnedToHub()
        {
            if (ReturnToHubButton)
                ReturnToHubButton.gameObject.SetActive(false);
        }

        protected virtual void OnCameraSelected()
        {
            if (ReturnToHubButton)
                ReturnToHubButton.gameObject.SetActive(true);
        }
    }
}
