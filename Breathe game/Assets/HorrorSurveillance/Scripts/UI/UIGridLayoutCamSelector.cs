using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HorrorSurveillance
{
    public class UIGridLayoutCamSelector : UICameraSelector
    {
        [SerializeField] private GameObject m_ButtonPrefab;
        [SerializeField] public Vector2Int m_GridSize = new Vector2Int(2, 2);

        private GridLayoutGroup m_GridLayout;

        private void Awake()
        {
            m_GridLayout = GetComponentInChildren<GridLayoutGroup>();
        }

        public override void Initialize(CameraSwitcher switcher)
        {
            base.Initialize(switcher);

            Debug.Assert(m_GridSize.x > 0 && m_GridSize.y > 0, "GridSize can't be <= 0", gameObject);

            if (m_GridSize.x > 0 && m_GridSize.y > 0)
            {
                RectTransform rectT = transform as RectTransform;

                m_GridLayout.cellSize = new Vector2(rectT.sizeDelta.x / m_GridSize.x, rectT.sizeDelta.y / m_GridSize.y);
            }

            foreach (var cam in switcher.Cameras)
            {
                var button = Instantiate(m_ButtonPrefab, m_GridLayout.transform);

                button.GetComponent<UICameraButton>().Fill(cam);
                button.GetComponent<Button>().onClick.AddListener(() =>
                {
                    switcher.GoToCamera(cam);
                });
            }
        }
    }
}