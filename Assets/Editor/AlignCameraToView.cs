using UnityEngine;
using UnityEditor;

public static class AlignCameraToView
{
    [MenuItem("Tools/Align Camera To Scene View %#k")] // Ctrl/Cmd + Shift + K
    private static void Align()
    {
        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null)
        {
            Debug.LogWarning("No active Scene view found.");
            return;
        }

        Camera cam = Camera.main;
        if (Selection.activeGameObject != null &&
            Selection.activeGameObject.TryGetComponent(out Camera selectedCam))
        {
            cam = selectedCam; // Prefer the selected camera if one is selected
        }

        if (cam == null)
        {
            Debug.LogWarning("No camera found. Select a camera or tag one as MainCamera.");
            return;
        }

        Undo.RecordObject(cam.transform, "Align Camera To Scene View");
        cam.transform.position = sceneView.camera.transform.position;
        cam.transform.rotation = sceneView.camera.transform.rotation;

        // Optionally match FOV too:
        // Undo.RecordObject(cam, "Align Camera FOV");
        // cam.fieldOfView = sceneView.camera.fieldOfView;
    }
}