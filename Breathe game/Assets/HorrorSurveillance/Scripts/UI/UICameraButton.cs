using UnityEngine;
using UnityEngine.UI;

namespace HorrorSurveillance
{
    public class UICameraButton : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI Name;
        public TMPro.TextMeshProUGUI ShortName;
        public RawImage Thumbnail;
        public Texture SelectedPreviewThumbnail;
        public bool DeactivateOnSelected;

        private SecurityCamera m_Cam;
        private Material m_Effect;

        private void Awake()
        {
            MessageBuffer<ReturnToHubMessage>.Subscribe(OnReturnToHub);
            MessageBuffer<CameraSelectedMessage>.Subscribe(OnCameraSelected);
        }

        private void OnDestroy()
        {
            MessageBuffer<ReturnToHubMessage>.Unsubscribe(OnReturnToHub);
            MessageBuffer<CameraSelectedMessage>.Unsubscribe(OnCameraSelected);
        }

        private void OnReturnToHub(ReturnToHubMessage msg)
        {
            if (DeactivateOnSelected)
            {
                gameObject.SetActive(true);
            }

            if (Thumbnail)
            {
                Thumbnail.texture = m_Cam.ThumbnailRenderTexture;
                Thumbnail.material = m_Effect;
            }
        }
        
        private void OnCameraSelected(CameraSelectedMessage msg)
        {
            if (msg.Camera == m_Cam)
            {
                if (Thumbnail)
                {
                    Thumbnail.texture = SelectedPreviewThumbnail;
                    Thumbnail.material = null;
                }

                if (DeactivateOnSelected)
                {
                    gameObject.SetActive(false);
                }
            }
            else
            {
                if (Thumbnail)
                {

                    Thumbnail.texture = m_Cam.ThumbnailRenderTexture;
                    Thumbnail.material = m_Effect;
                }

                if (DeactivateOnSelected)
                {
                    gameObject.SetActive(true);
                }
            }
        }

        public void Fill(SecurityCamera cam)
        {
            m_Cam = cam;

            if (Name)
                Name.text = cam.Name;

            if (ShortName)
                ShortName.text = cam.ShortName;

            if (Thumbnail) 
            {
                Thumbnail.texture = cam.ThumbnailRenderTexture;
                
                m_Effect = cam.Effect;
                Thumbnail.material = m_Effect;
            }
        }
    }
}