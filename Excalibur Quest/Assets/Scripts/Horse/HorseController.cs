using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[RequireComponent(typeof(CharacterController))]
public class HorseController : MonoBehaviour
{
    [Header("Mounting")]
    public Transform mountPoint;
    public Transform dismountPoint;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float turnSpeed = 100f;
    [SerializeField] private float gravity = -25f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string turnParameter = "Turn";

    [Header("Audio")]
    [SerializeField] private AudioArrayObject movementAudioClips;
    [SerializeField] private float movementAudioInterval = 0.5f;
    [SerializeField] private AudioArrayObject neighsAndSnorts;
    [SerializeField] private float neighInterval = 10f;
    [SerializeField] private float neighVolume = 1f;

    private CharacterController controller;
    private InputSystem_Actions inputActions;
    private PlayerController rider;
    private Coroutine neighRoutine;

    private float verticalVelocity;
    private float movementAudioTimer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        neighRoutine = StartCoroutine(PlayNeighsAndSnortsRoutine());
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        if (neighRoutine != null)
        {
            StopCoroutine(neighRoutine);
            neighRoutine = null;
        }
    }

    private void Update()
    {
        ApplyGravity();

        if (rider == null)
            return;

        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();

        float speed = inputActions.Player.Sprint.IsPressed()
            ? sprintSpeed
            : walkSpeed;

        transform.Rotate(
            Vector3.up,
            input.x * turnSpeed * Time.deltaTime
        );

        Vector3 movement =
            transform.forward * input.y * speed;

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        PlayMovementAudio(input.y);

        animator.SetFloat(
            speedParameter,
            Mathf.Abs(input.y),
            0.15f,
            Time.deltaTime
        );

        animator.SetFloat(
            turnParameter,
            input.x,
            0.15f,
            Time.deltaTime
        );
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        if (rider == null)
        {
            controller.Move(
                Vector3.up * verticalVelocity * Time.deltaTime
            );
        }
    }

    public void SetRider(PlayerController player)
    {
        rider = player;
    }

    public void RemoveRider()
    {
        rider = null;

        animator.SetFloat(speedParameter, 0f);
        animator.SetFloat(turnParameter, 0f);
    }

    private void PlayMovementAudio(float movementInput)
    {
        movementAudioTimer -= Time.deltaTime;

        if (Mathf.Abs(movementInput) > 0.01f)
        {
            if (movementAudioTimer <= 0f && movementAudioClips != null)
            {
                movementAudioClips.PlayRandomAudioClip(transform);
                movementAudioTimer = movementAudioInterval;
            }
        }
        else
        {
            movementAudioTimer = 0f;
        }
    }

    private IEnumerator PlayNeighsAndSnortsRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(neighInterval);

            if (neighsAndSnorts != null)
                neighsAndSnorts.PlayRandomAudioClip(transform, neighVolume);
        }
    }
}

