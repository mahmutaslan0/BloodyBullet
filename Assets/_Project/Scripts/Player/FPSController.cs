using UnityEngine;
using UnityEngine.InputSystem;

// Birinci şahıs hareket ve fareyle bakış (projenin Input Actions dosyasıyla).
[RequireComponent(typeof(CharacterController))]
public class FPSController : MonoBehaviour {
    const float WalkSpeed = 5f, SprintSpeed = 8f, Acceleration = 12f, JumpHeight = 1.1f, Gravity = -20f;
    const float LookSensitivity = 0.12f, MaxPitch = 85f, RecoilRecovery = 18f;
    [SerializeField] Transform cameraPivot;
    CharacterController controller;
    InputAction moveAction, lookAction, jumpAction, sprintAction;
    Vector3 planarVelocity;
    float verticalVelocity, pitch;
    Vector2 recoil; // x: yukarı tepme, y: yana sapma

    public Vector3 Velocity => planarVelocity + Vector3.up * verticalVelocity;
    public bool IsGrounded => controller.isGrounded;

    void Awake() {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Player/Move", true);
        lookAction = InputSystem.actions.FindAction("Player/Look", true);
        jumpAction = InputSystem.actions.FindAction("Player/Jump", true);
        sprintAction = InputSystem.actions.FindAction("Player/Sprint", true);
    }

    void OnEnable() {
        InputSystem.actions.FindActionMap("Player", true).Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable() {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update() {
        Vector2 look = lookAction.ReadValue<Vector2>() * LookSensitivity; // bakış: gövde sağa-sola, kamera yukarı-aşağı
        transform.Rotate(Vector3.up, look.x, Space.Self);
        pitch = Mathf.Clamp(pitch - look.y, -MaxPitch, MaxPitch);
        recoil = Vector2.MoveTowards(recoil, Vector2.zero, RecoilRecovery * Time.deltaTime);
        cameraPivot.localRotation = Quaternion.Euler(Mathf.Clamp(pitch - recoil.x, -MaxPitch, MaxPitch), recoil.y, 0f);

        Vector2 input = moveAction.ReadValue<Vector2>(); // hareket: hızlanarak yürü/koş
        float speed = sprintAction.IsPressed() ? SprintSpeed : WalkSpeed;
        Vector3 target = (transform.right * input.x + transform.forward * input.y) * speed;
        planarVelocity = Vector3.MoveTowards(planarVelocity, target, Acceleration * speed * Time.deltaTime);
        if (controller.isGrounded) {
            verticalVelocity = -2f; // karakteri yere yapışık tutar
            if (jumpAction.WasPressedThisFrame()) verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }
        verticalVelocity += Gravity * Time.deltaTime;
        controller.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    // Bakışı yukarı (ve biraz yana) iter; kendiliğinden geri gelir.
    public void AddRecoil(float pitchUp, float yawJitter) {
        recoil.x = Mathf.Min(recoil.x + pitchUp, 12f);
        recoil.y = Mathf.Clamp(recoil.y + Random.Range(-yawJitter, yawJitter), -4f, 4f);
    }
}
