using UnityEngine;
using UnityEngine.UI;

namespace HorrorSurveillance
{
    public class UIMapCamSelector : UICameraSelector
    {
        [Tooltip("These buttons will be assigned to your cameras in the same order assigned on CameraSwitcher")]
        public UICameraButton[] OrderedButtons;

        public override void Initialize(CameraSwitcher switcher)
        {
            base.Initialize(switcher);

            Debug.Assert(OrderedButtons.Length == switcher.Cameras.Length, "The number of map buttons and cameras on CameraSwitcher do not match");

            int index = 0;
            foreach (var cam in switcher.Cameras)
            {
                var button = OrderedButtons[index];

                button.GetComponent<UICameraButton>().Fill(cam);
                button.GetComponent<Button>().onClick.AddListener(() =>
                {
                    switcher.GoToCamera(cam);
                });

                ++index;
            }
        }
    }
}