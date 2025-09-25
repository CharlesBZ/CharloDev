using UnityEngine;

namespace CharloDev.Utils {

    public class CreateParentForSelected : MonoBehaviour {

        [ContextMenu("Create Parent For Selected")]
        private void CreateParent() {
            if (UnityEditor.Selection.transforms.Length == 0) {
                Debug.LogWarning("No objects selected.");
                return;
            }

            GameObject parent = new GameObject("New Parent");
            Transform parentTransform = parent.transform;

            // Calculate the center position of all selected objects
            Vector3 centerPosition = Vector3.zero;
            foreach (Transform selectedTransform in UnityEditor.Selection.transforms) {
                centerPosition += selectedTransform.position;
            }
            centerPosition /= UnityEditor.Selection.transforms.Length;

            parentTransform.position = centerPosition;

            // Set the parent of each selected object to the new parent
            foreach (Transform selectedTransform in UnityEditor.Selection.transforms) {
                selectedTransform.SetParent(parentTransform, true);
            }

            // Select the new parent object
            UnityEditor.Selection.activeGameObject = parent;
        }
    }
}
