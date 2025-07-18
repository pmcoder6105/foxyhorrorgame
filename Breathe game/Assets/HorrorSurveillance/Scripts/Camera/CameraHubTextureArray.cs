using UnityEngine;

namespace HorrorSurveillance
{
    public class CameraHubTextureArray : MonoBehaviour
    {
        [SerializeField] private Material m_HubMaterial;
        [SerializeField] private string m_ArrayProperty = "_CameraArray";
        [SerializeField] private string m_CountProperty = "_CameraCount";

        private CameraSwitcher m_CameraSwitcher;
        private Texture2DArray m_TextureArray;

        private void Start()
        {
            m_CameraSwitcher = GetComponent<CameraSwitcher>();
            m_TextureArray = new Texture2DArray(SecurityCamera.k_ThumbnailRTSize.x, SecurityCamera.k_ThumbnailRTSize.y, m_CameraSwitcher.Cameras.Length, TextureFormat.RGBA32, false, true, true);
            m_HubMaterial.SetTexture(m_ArrayProperty, m_TextureArray);
            m_HubMaterial.SetFloat(m_CountProperty, m_CameraSwitcher.Cameras.Length);
        }

        private void Update()
        {
            //for(int i = 0; i < m_CameraSwitcher.Cameras.Length; ++i)
            //{
            //    var rt = m_CameraSwitcher.Cameras[i].ThumbnailRenderTexture;
            //    if (rt)
            //        Graphics.CopyTexture(rt, 0, m_TextureArray, i);
            //}   
        }
    }
}