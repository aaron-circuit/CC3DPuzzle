using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

[RequireComponent(typeof(CharacterController))]
public class PlayerInputHandler : MonoBehaviour
{
    [Header("Control Mapping")]
    [SerializeField] private InputActionReference forwardMovementRef;
    [SerializeField] private InputActionReference strafeMovementRef;
    [SerializeField] private InputActionReference turnMovementRef, pitchMovementRef, jumpMovementRef;


    [Header("Speeds")]
    [SerializeField] private float characterWalkSpeed = 2f;
    [SerializeField] private float characterTurnSpeed = 2f;
    [SerializeField] private float characterPitchSpeed = 20f;

    [Header("Limits")]
    [SerializeField] private float pitchMin = -40f;
    [SerializeField] private float pitchMax = 40f;

    [Header("Attached Transforms")]
    [SerializeField] private Transform cameraTransform;

    [Header("Jump Controls")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Physics")]
    [SerializeField] private float pushPower = 2f;

    [Header("Options")]
    [SerializeField] private bool invertVertical = false;


    private CharacterController characterController;
    private float cameraPitch;
    private float verticalSpeed;
    public bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TryGetComponent<CharacterController>(out characterController);
    }

    // Update is called once per frame
    void Update()
    {
        CheckInput();
        ApplyGravity();
        CheckGround();
    }

    private void CheckInput()
    {
        if (forwardMovementRef == null || turnMovementRef == null || strafeMovementRef == null || jumpMovementRef == null)
        {
            Debug.LogWarning("Make sure movement actions are configured in Player Input Handler.");
            return;
        }

        characterController.SimpleMove(
            ((transform.forward * forwardMovementRef.action.ReadValue<float>()) +
            (transform.right * strafeMovementRef.action.ReadValue<float>())) *
            characterWalkSpeed
            );
        transform.Rotate(transform.up, turnMovementRef.action.ReadValue<float>() * characterTurnSpeed);

        if (jumpMovementRef.action.WasPressedThisFrame() && isGrounded)
        {
            Jump();
        }

        if (cameraTransform == null)
        {
            Debug.LogWarning("Make sure camera transform is set in Player Input Handler.");
            return;
        }

        float pitchMove = invertVertical ? -pitchMovementRef.action.ReadValue<float>() : pitchMovementRef.action.ReadValue<float>();
        cameraPitch += pitchMove * characterPitchSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(cameraPitch, pitchMin, pitchMax);
        cameraTransform.localEulerAngles = new Vector3(cameraPitch, 0, 0);

    }

    private void ApplyGravity()
    {
        // v = u + at
        verticalSpeed += gravity * Time.deltaTime;

        // TODO: Clamp fall speed

        characterController.Move(Vector3.up * verticalSpeed * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        if (body == null || body.isKinematic) return;
        // Kinematic: not driven by physics, but physics will effect it
        //  This object can't be pushed around if it's kinematic (or static)

        if (hit.moveDirection.y < -0.3f) return; // it's under us

        Vector3 push = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z) * pushPower / body.mass;
        body.linearVelocity = new Vector3(push.x, body.linearVelocity.y, push.z);
    }
    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(
            transform.position,
            groundCheckRadius,
            groundMask);

        if (isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -2f;
        }
    }

    private void Jump()
    {
        // the speed that rises exactly jumpHeight
        verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }


}
