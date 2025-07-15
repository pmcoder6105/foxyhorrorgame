using UnityEngine;

namespace HorrorSurveillance
{
    public class TimeTickMessage : BaseMessage
    {
        public int Hour;
        public int Minute;
    }

    public class TimeManager : MonoBehaviour
    {
        [SerializeField] int m_StartingHour = 0;
        [SerializeField] int m_StartingMinute = 0;
        [SerializeField] float m_TickRate = 1.0f;
        [SerializeField] float m_TickSeconds = 60.0f;
        [SerializeField] bool m_ScaleTimeOnPause = true;

        private System.DateTime m_StartTime;

        private TimeTickMessage m_TickMessage = new TimeTickMessage();

        private void Start()
        {
            // Set the starting time
            m_StartTime = new System.DateTime(System.DateTime.Now.Year, System.DateTime.Now.Month, System.DateTime.Now.Day, m_StartingHour, m_StartingMinute, 0);
            Resume();
        }

        private void Tick()
        {
            m_StartTime = m_StartTime.AddSeconds(m_TickSeconds);

            m_TickMessage.Hour = m_StartTime.Hour;
            m_TickMessage.Minute = m_StartTime.Minute;
            MessageBuffer<TimeTickMessage>.Dispatch(m_TickMessage);
        }

        public void Pause()
        {
            CancelInvoke();
            if (m_ScaleTimeOnPause)
                Time.timeScale = 0;
        }

        public void Resume()
        {
            InvokeRepeating(nameof(Tick), 0.0f, m_TickRate);
            if (m_ScaleTimeOnPause)
                Time.timeScale = 1;
        }
    }
}