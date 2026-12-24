using UnityEngine;

namespace CS3.Gameplay.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float crouchSpeed = 3f;
        public float jumpHeight = 1.5f;
        public float gravity = -20f;
        
        [Header("Ground Check")]
        public Transform groundCheck;
        public float groundDistance = 0.4f;
        public LayerMask groundMask;
        
        [Header("Smoothing")]
        public float acceleration = 10f;
        public float deceleration = 15f;
        
        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private bool isCrouching;
        private bool isRunning;
        private float currentSpeed;
        
        private void Start()
        {
            controller = GetComponent<CharacterController>();
            currentSpeed = walkSpeed;
        }
        
        private void Update()
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
            
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
            
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            
            Vector3 move = transform.right * x + transform.forward * z;
            
            // Speed control
            if (Input.GetKey(KeyCode.LeftShift) && !isCrouching)
            {
                currentSpeed = Mathf.Lerp(currentSpeed, runSpeed, Time.deltaTime * acceleration);
            }
            else if (isCrouching)
            {
                currentSpeed = Mathf.Lerp(currentSpeed, crouchSpeed, Time.deltaTime * acceleration);
            }
            else
            {
                currentSpeed = Mathf.Lerp(currentSpeed, walkSpeed, Time.deltaTime * deceleration);
            }
            
            controller.Move(move * currentSpeed * Time.deltaTime);
            
            // Jump
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            
            // Crouch
            if (Input.GetKeyDown(KeyCode.C))
            {
                isCrouching = !isCrouching;
                controller.height = isCrouching ? 1f : 2f;
                controller.center = isCrouching ? new Vector3(0, -0.5f, 0) : Vector3.zero;
            }
            
            // Gravity
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
