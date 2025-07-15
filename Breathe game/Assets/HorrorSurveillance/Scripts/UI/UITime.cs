using TMPro;
using UnityEngine;

namespace HorrorSurveillance
{
    public class UITime : MonoBehaviour
    {
        public TextMeshProUGUI TimeText;

        private void Awake()
        {
            MessageBuffer<TimeTickMessage>.Subscribe(OnTimeTick);
        }

        private void OnDestroy()
        {
            MessageBuffer<TimeTickMessage>.Unsubscribe(OnTimeTick);
        }

        void OnTimeTick(TimeTickMessage msg)
        {
            string formattedTime = string.Format("{0:D2}:{1:D2}", msg.Hour, msg.Minute);
            TimeText.text = formattedTime;
        }
    }
}