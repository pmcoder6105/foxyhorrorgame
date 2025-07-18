using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace HorrorSurveillance
{
    public class ReturnToHubMessage : BaseMessage { }
    public class CameraSelectedMessage : BaseMessage 
    {
        public SecurityCamera Camera;
        public int Index;
    }

    [RequireComponent(typeof(AudioSource))]
    public class CameraSwitcher : MonoBehaviour
    {
        [SerializeField] private RawImage m_CameraRTViewer;

        [FormerlySerializedAs("HudCamera")]
        public Camera HubCamera;
        public SecurityCamera[] Cameras;
        public SecurityCamera DefaultCamera;
        public SoundCue[] SwitchCues;
        public SoundCue[] ReturnHubCues;
        public UICameraSelector[] CameraSelectors;

        [Space(10)]
        public UnityEvent OnCameraSelected;
        public UnityEvent OnReturnedToHub;

        private AudioSource m_AudioSource;
        private SecurityCamera m_CurrentCamera;
        private CameraSelectedMessage m_CamSelectedMsg = new CameraSelectedMessage();

        

        private void Awake()
        {
            m_AudioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            // Needs to be done on Start to allow time for RT creation on awake
            var camSelectors = CameraSelectors;
            foreach (var camSelector in camSelectors) 
            {
                if (camSelector != null)
                    camSelector.Initialize(this);
            }

            Debug.Assert(DefaultCamera || HubCamera, "If there isn't a Hub camera assigned then a default camera is required", gameObject);

            if (DefaultCamera)
                GoToCamera(DefaultCamera);
            else
                ReturnToHub(); // Call this to initialize if something requires it
            
            
        }

        public void ReturnToHub()
        {
            if (m_CurrentCamera)
            {
                m_CurrentCamera.Deactivate();
                m_CurrentCamera = null;
            }

            m_CameraRTViewer.texture = null;
            m_CameraRTViewer.material = null;
            m_CameraRTViewer.gameObject.SetActive(false);

            OnReturnedToHub?.Invoke();

            MessageBuffer<ReturnToHubMessage>.Dispatch();

            if (ReturnHubCues.Length > 0)
            {
                SoundCue cue = ReturnHubCues[UnityEngine.Random.Range(0, ReturnHubCues.Length)];
                AudioClip clip = cue.GetClip(out float volume, out float pitch);
                m_AudioSource.volume = volume;
                m_AudioSource.pitch = pitch;
                m_AudioSource.PlayOneShot(clip);
            }
        }

        public void GoToCamera(int index)
        {
            GoToCamera(Cameras[index]);
            
            
        }

        public void GoToCamera(SecurityCamera camera)
        {
            
            
            if (m_CurrentCamera)
                m_CurrentCamera.Deactivate();

            m_CurrentCamera = camera;
            m_CurrentCamera.Activate();
            
            m_CameraRTViewer.texture = m_CurrentCamera.RenderTexture;
            m_CameraRTViewer.material = m_CurrentCamera.Effect;
            m_CameraRTViewer.gameObject.SetActive(true);

            OnCameraSelected?.Invoke();

            m_CamSelectedMsg.Index = Array.IndexOf(Cameras, camera);
            m_CamSelectedMsg.Camera = m_CurrentCamera;
            MessageBuffer<CameraSelectedMessage>.Dispatch(m_CamSelectedMsg);

            if (SwitchCues.Length > 0)
            {
                SoundCue cue = SwitchCues[UnityEngine.Random.Range(0, SwitchCues.Length)];
                AudioClip clip = cue.GetClip(out float volume, out float pitch);
                m_AudioSource.volume = volume;
                m_AudioSource.pitch = pitch;
                m_AudioSource.PlayOneShot(clip);
            }
            
        }
    }
}