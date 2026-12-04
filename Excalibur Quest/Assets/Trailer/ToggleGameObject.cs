using UnityEngine;

public class ToggleGameObject : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private KeyCode toggleKey = KeyCode.Keypad1;

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleVisibility();
        }
    }

    private void ToggleVisibility()
    {
        if (targetObject != null)
        {
            targetObject.SetActive(!targetObject.activeSelf);
        }
    }
}
