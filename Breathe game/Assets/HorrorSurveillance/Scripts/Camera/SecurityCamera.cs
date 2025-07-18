using UnityEngine;
using UnityEngine.Events;

namespace HorrorSurveillance 
{ 
    public class SecurityCamera : MonoBehaviour
    {
        public static Vector2Int k_ThumbnailRTSize = new Vector2Int(512, 256);
        private static int k_SeedHash = Shader.PropertyToID("_Seed");

        public string Name;
        public string ShortName;
        public Material Effect;
        
        public UnityEvent OnActivate;
        public UnityEvent OnDeactivate;

        private float m_Seed;
        [SerializeField] private AudioClip nightVisionToggle;

        public RenderTexture RenderTexture {
            get;
            private set;
        }
        public RenderTexture ThumbnailRenderTexture
        {
            get;
            private set;
        }


        private Camera m_Camera;

        private void Awake()
        {
            m_Seed = Random.value;
            m_Camera = GetComponent<Camera>();
          
            RenderTexture = new RenderTexture(Screen.width, Screen.height, 16);
            RenderTexture.name = "RT_" + name;
            RenderTexture.wrapMode = TextureWrapMode.Clamp;

            ThumbnailRenderTexture = new RenderTexture(k_ThumbnailRTSize.x, k_ThumbnailRTSize.y, 16);
            ThumbnailRenderTexture.name = "RT_Thumbnail_" + name;
            ThumbnailRenderTexture.wrapMode = TextureWrapMode.Clamp;

            m_Camera.targetTexture = ThumbnailRenderTexture;
        }

        public void Activate()
        {
            m_Camera.targetTexture = RenderTexture;
            OnActivate?.Invoke();
            GetComponent<AudioSource>().PlayOneShot(nightVisionToggle);
        }

        public void Deactivate()
        {
            m_Camera.targetTexture = ThumbnailRenderTexture;
            OnDeactivate?.Invoke();
        }
    }
}