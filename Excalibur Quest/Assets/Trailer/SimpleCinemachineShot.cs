using System.Collections;
using UnityEngine;

public class SimpleCinemachineShot : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private GameObject cinemachineCameraTransform;

    [Header("Movement Points")]
    [SerializeField] private Transform transformA;
    [SerializeField] private Transform transformB;

    [Header("Settings")]
    [SerializeField] private float moveDuration = 3f;
    [SerializeField] private KeyCode triggerKey = KeyCode.Keypad1;

    private Coroutine movementCoroutine;

    private void Start()
    {
        if (cinemachineCameraTransform != null)
        {
            cinemachineCameraTransform.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(triggerKey))
        {
            PlayShot();
        }
    }

    public void PlayShot()
    {
        if (cinemachineCameraTransform == null ||
            transformA == null ||
            transformB == null)
        {
            Debug.LogError("SimpleCinemachineShot is missing references.");
            return;
        }

        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        cinemachineCameraTransform.SetActive(true);
        movementCoroutine = StartCoroutine(MoveCamera());
    }

    private IEnumerator MoveCamera()
    {
        float elapsedTime = 0f;

        cinemachineCameraTransform.transform.SetPositionAndRotation(
            transformA.position,
            transformA.rotation
        );

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / moveDuration);
            progress = Mathf.SmoothStep(0f, 1f, progress);

            cinemachineCameraTransform.transform.position =
                Vector3.Lerp(transformA.position, transformB.position, progress);

            cinemachineCameraTransform.transform.rotation =
                Quaternion.Slerp(transformA.rotation, transformB.rotation, progress);

            yield return null;
        }

        cinemachineCameraTransform.transform.SetPositionAndRotation(
            transformB.position,
            transformB.rotation
        );
    }
}