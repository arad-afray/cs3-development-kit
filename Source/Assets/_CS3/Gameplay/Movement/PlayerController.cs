using UnityEngine;
using CS3.Core;
using CS3.Core.Events;

namespace CS3.Gameplay.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 5.5f;
        [SerializeField] private float sprintSpeed = 7.5f;
        [SerializeField] private float crouchSpeed = 3.0f;
        [SerializeField] private float jumpForce = 5.0f;
        [SerializeField] private float gravity = -20f;

        [Header("CS2-like Movement")]
        [SerializeField] private float acceleration = 12f;
        [SerializeField] private float deceleration = 10f;
        [SerializeField] private float airControl = 0.3f;
        [SerializeField] private float counterStrafePower = 15f;

        [Header("Mouse Look")]
        [SerializeField] private float mouseSensitivity = 2.5f;
        [SerializeField] private float clampAngle = 85f;

        [Header("References")]
        [SerializeField] private Transform cameraHolder;

        private CharacterController controller;
        private Vector3 velocity;
        private Vector3 moveDirection;
        private float verticalRotation = 0f;
        private bool isGrounded;
        private bool isCrouching;
        private bool isSprinting;
        private bool isFrozen;
        private float currentSpeed;
        private Vector3 lastMoveInput;

        public bool IsGrounded => isGrounded;
        public bool IsCrouching => isCrouching;
        public bool IsSprinting => isSprinting;
        public bool IsFrozen => isFrozen;
        public float CurrentSpeed => currentSpeed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraHolder == null)
            {
                cameraHolder = Camera.main?.transform;
            }
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnEnable()
        {
            GameEvents.OnFreezeTimeStarted += Freeze;
            GameEvents.OnFreezeTimeEnded += Unfreeze;
        }

        private void OnDisable()
        {
            GameEvents.OnFreezeTimeStarted -= Freeze;
            GameEvents.OnFreezeTimeEnded -= Unfreeze;
        }

        private void Update()
        {
            HandleMouseLook();
            if (!isFrozen)
            {
                HandleMovement();
            }
        }

        private void HandleMouseLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            verticalRotation -= mouseY;
            verticalRotation = Mathf.Clamp(verticalRotation, -clampAngle, clampAngle);

            if (cameraHolder != null)
            {
                cameraHolder.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
            }
            transform.Rotate(Vector3.up * mouseX);
        }

        private void HandleMovement()
        {
            isGrounded = controller.isGrounded;

            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

            isSprinting = Input.GetKey(KeyCode.LeftShift) && vertical > 0 && !isCrouching;
            
            if (Input.GetKeyDown(KeyCode.C))
            {
                ToggleCrouch();
            }

            float targetSpeed = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : walkSpeed);

            if (isGrounded)
            {
                // Counter-strafing
                if (inputDir.magnitude < 0.1f && lastMoveInput.magnitude > 0.1f)
                {
                    moveDirection = Vector3.Lerp(moveDirection, Vector3.zero, counterStrafePower * Time.deltaTime);
                }

                Vector3 desiredMove = transform.right * inputDir.x + transform.forward * inputDir.z;
                desiredMove *= targetSpeed;

                float accel = inputDir.magnitude > 0.1f ? acceleration : deceleration;
                moveDirection = Vector3.Lerp(moveDirection, desiredMove, accel * Time.deltaTime);

                if (Input.GetButtonDown("Jump"))
                {
                    velocity.y = jumpForce;
                }
            }
            else
            {
                Vector3 desiredMove = transform.right * inputDir.x + transform.forward * inputDir.z;
                desiredMove *= targetSpeed * airControl;
                moveDirection += desiredMove * Time.deltaTime;
                moveDirection = Vector3.ClampMagnitude(moveDirection, targetSpeed);
            }

            lastMoveInput = inputDir;
            currentSpeed = moveDirection.magnitude;

            velocity.y += gravity * Time.deltaTime;
            controller.Move(moveDirection * Time.deltaTime + velocity * Time.deltaTime);

            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        private void ToggleCrouch()
        {
            isCrouching = !isCrouching;
            controller.height = isCrouching ? 1.0f : 2.0f;
            controller.center = isCrouching ? new Vector3(0, 0.5f, 0) : new Vector3(0, 1f, 0);
            
            if (cameraHolder != null)
            {
                cameraHolder.localPosition = isCrouching ? new Vector3(0, 0.5f, 0) : new Vector3(0, 0.5f, 0);
            }
        }

        private void Freeze() { isFrozen = true; }
        private void Unfreeze() { isFrozen = false; }
    }
}