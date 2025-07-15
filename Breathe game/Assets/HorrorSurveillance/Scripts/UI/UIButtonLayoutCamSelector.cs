using UnityEngine;
using UnityEngine.UI;

namespace HorrorSurveillance
{
    public class UIButtonLayoutCamSelector : UICameraSelector
    {
        [SerializeField] private GameObject m_ButtonPrefab;
        [SerializeField] private Transform m_ListPanel;

        public override void Initialize(CameraSwitcher switcher)
        {
            base.Initialize(switcher);

            foreach (var cam in switcher.Cameras)
            {
                var button = Instantiate(m_ButtonPrefab, m_ListPanel);

                button.GetComponent<UICameraButton>().Fill(cam);
                button.GetComponent<Button>().onClick.AddListener(() =>
                {
                    switcher.GoToCamera(cam);
                });
            }
        }
    }
}
