using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HorrorSurveillance
{
    [CreateAssetMenu(menuName = "Horror Surveillance/Core Prefabs")]
    public class HSCorePrefabs : ScriptableObject
    {
        [SerializeField] private HSCorePrefabs m_Prototype;

        
        [Header("UI")]
        [SerializeField] private GameObject m_CameraInfo;
        [SerializeField] private GameObject m_TimeInfo;

        private Dictionary<string, List<GameObject>> m_MappedPrefabs;

        public Dictionary<string, List<GameObject>> GetMappedPrefabs()
        {
            return m_MappedPrefabs;
        }

        private void OnEnable()
        {
            m_MappedPrefabs = new Dictionary<string, List<GameObject>>();

            List<GameObject> rootGO = new List<GameObject>();
           // Add(rootGO, m_GameManager, m_Prototype?.m_GameManager);
            

            List<GameObject> uiGO = new List<GameObject>();
            Add(uiGO, m_CameraInfo, m_Prototype?.m_CameraInfo);
            Add(uiGO, m_TimeInfo, m_Prototype?.m_TimeInfo);
          
            m_MappedPrefabs.Add("", rootGO);
            m_MappedPrefabs.Add("UI", uiGO);
        }

        private void Add(List<GameObject> list, GameObject go, GameObject fallback)
        {
            GameObject gameObject = go != null ? go : fallback;
            if (gameObject)
                list.Add(gameObject);
        }
    }

}
