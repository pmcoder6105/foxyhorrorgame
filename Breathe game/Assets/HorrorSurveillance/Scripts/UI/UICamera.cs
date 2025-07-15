using TMPro;
using UnityEngine;

namespace HorrorSurveillance
{
    public class UICamera : MonoBehaviour
    {
        public TextMeshProUGUI CameraIndex;
        public TextMeshProUGUI CameraName;

        private void Awake()
        {
            MessageBuffer<ReturnToHubMessage>.Subscribe(OnReturnToHub);
            MessageBuffer<CameraSelectedMessage>.Subscribe(OnCameraSelected);

            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            MessageBuffer<ReturnToHubMessage>.Unsubscribe(OnReturnToHub);
            MessageBuffer<CameraSelectedMessage>.Unsubscribe(OnCameraSelected);
        }

        private void OnReturnToHub(ReturnToHubMessage msg)
        {
            gameObject.SetActive(false);
        }

        private void OnCameraSelected(CameraSelectedMessage msg)
        {
            if (CameraIndex)
                CameraIndex.text = msg.Index.ToString();

            if (CameraName)
                CameraName.text = msg.Camera.Name;

            gameObject.SetActive(true);
        }
    }
}