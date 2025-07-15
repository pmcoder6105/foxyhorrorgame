using UnityEngine;
using UnityEngine.Events;

namespace HorrorSurveillance
{
    public class TimeCallback : MonoBehaviour
    {
        public int Hour;
        public int Minute;
        public UnityEvent OnTime;

        private bool m_Triggered;

        private void OnEnable()
        {
            MessageBuffer<TimeTickMessage>.Subscribe(OnTimeTick);
        }

        private void OnDisable()
        {
            MessageBuffer<TimeTickMessage>.Unsubscribe(OnTimeTick);
        }

        void OnTimeTick(TimeTickMessage msg)
        {
            if (!m_Triggered)
            {
                if (msg.Hour > Hour || (msg.Hour == Hour && msg.Minute >= Minute))
                {
                    Debug.Log("tirgger");
                    OnTime?.Invoke();
                    m_Triggered = true;
                }
            }
            else
            {
                if (msg.Hour < Hour || (msg.Hour == Hour && msg.Minute < Minute))
                    m_Triggered = false;
            }
        }
    }
}