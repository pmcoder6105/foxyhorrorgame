using UnityEngine;
using UnityEditor;

namespace HorrorSurveillance
{
    [CustomEditor(typeof(CameraUtils))]
    public class CameraUtilsEditor : Editor
    {
        private Camera m_Camera;
        
        public void OnEnable()
        {
            if (!Application.isPlaying)
            {
                var preview = target as CameraUtils;
                m_Camera = preview.GetComponent<Camera>();
            }
        }

        public override void OnInspectorGUI()
        {
            if (GUILayout.Button(new GUIContent("Go to POV", "Moves the editor camera to this POV")))
            {
                var sceneView = SceneView.lastActiveSceneView;

                sceneView.camera.transform.position = m_Camera.transform.position;
                sceneView.camera.transform.rotation = m_Camera.transform.rotation;
                sceneView.camera.fieldOfView = 10;
                sceneView.AlignViewToObject(sceneView.camera.transform);

            }

            if (GUILayout.Button(new GUIContent("Move to viewport POV", "Moves the camera to the scene view position/rotation")))
            {
                var sceneView = SceneView.lastActiveSceneView;

                m_Camera.transform.position = sceneView.camera.transform.position;
                m_Camera.transform.rotation = sceneView.camera.transform.rotation;

                EditorUtility.SetDirty(m_Camera.transform);
            }
        }

    }
}
