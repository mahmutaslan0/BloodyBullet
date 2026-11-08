using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Player
{
    /// <summary>First-person movement and mouse look using the project-wide Input Actions.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class FPSController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Transform cameraPivot;

        [Header("Movement")]
        [SerializeField] float walkSpeed = 5f;
        [SerializeField] float sprintSpeed = 8f;
        [SerializeField] float acceleration = 12f;
        [SerializeField] float jumpHeight = 1.1f;
        [SerializeField] float gravity = -20f;

        [Header("Look")]
        [SerializeField] float lookSensitivity = 0.12f;
        [SerializeField] float maxPitch = 85f;

        [Header("Recoil")]
        [Tooltip("How fast the view returns after a recoil kick (degrees per second).")]
        [SerializeField] float recoilRecovery = 18f;

        CharacterController controller;
        InputAction moveAction, lookAction, jumpAction, sprintAction;
        Vector3 planarVelocity;
        float verticalVelocity, pitch;
        Vector2 recoil; // x = pitch up, y = yaw

        public Vector3 Velocity => planarVelocity + Vector3.up * verticalVelocity;
        public bool IsGrounded => controller.isGrounded;
        public bool InputEnabled { get; set; } = true;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;

            var actions = InputSystem.actions;
            moveAction = actions.FindAction("Player/Move", true);
            lookAction = actions.FindAction("Player/Look", true);
            jumpAction = actions.FindAction("Player/Jump", true);
            sprintAction = actions.FindAction("Player/Sprint", true);
        }

        void OnEnable()
        {
            InputSystem.actions.FindActionMap("Player", true).Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
            if (InputEnabled) Look();
            recoil = Vector2.MoveTowards(recoil, Vector2.zero, recoilRecovery * Time.deltaTime);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(Mathf.Clamp(pitch - recoil.x, -maxPitch, maxPitch), recoil.y, 0f);
            Move();
        }

        /// <summary>Kicks the view up (and slightly sideways); it recovers on its own.</summary>
        public void AddRecoil(float pitchUp, float yawJitter)
        {
            recoil.x = Mathf.Min(recoil.x + pitchUp, 12f);
            recoil.y = Mathf.Clamp(recoil.y + Random.Range(-yawJitter, yawJitter), -4f, 4f);
        }

        void Look()
        {
            Vector2 delta = lookAction.ReadValue<Vector2>() * lookSensitivity;
            transform.Rotate(Vector3.up, delta.x, Space.Self);
            pitch = Mathf.Clamp(pitch - delta.y, -maxPitch, maxPitch);
        }

        void Move()
        {
            Vector2 input = InputEnabled ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            float speed = InputEnabled && sprintAction.IsPressed() ? sprintSpeed : walkSpeed;
            Vector3 target = (transform.right * input.x + transform.forward * input.y) * speed;
            planarVelocity = Vector3.MoveTowards(planarVelocity, target, acceleration * speed * Time.deltaTime);

            if (controller.isGrounded)
            {
                verticalVelocity = -2f; // keeps the controller snapped to the ground
                if (InputEnabled && jumpAction.WasPressedThisFrame())
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            verticalVelocity += gravity * Time.deltaTime;

            controller.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
    }
}
