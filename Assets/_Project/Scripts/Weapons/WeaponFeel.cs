using UnityEngine;
using UnityEngine.InputSystem;

// Kameranın altındaki silahın el hareketi: fareyle sallanma, yürürken sekme ve her atışta geri tepme.
public class WeaponFeel : MonoBehaviour {
    [SerializeField] FPSController controller;
    InputAction lookAction;
    Vector3 basePos, swayPos, bob, recoilPos;
    Quaternion baseRot;
    Vector2 swayRot;
    float recoilPitch, bobTime;

    void Awake() {
        basePos = transform.localPosition;
        baseRot = transform.localRotation;
        lookAction = InputSystem.actions.FindAction("Player/Look", true);
    }

    void OnEnable() => Weapon.Fired += OnFired;
    void OnDisable() => Weapon.Fired -= OnFired;

    void OnFired(WeaponData weapon, bool hitEnemy) {
        recoilPos += Vector3.back * (0.06f * weapon.kick);
        recoilPitch += 8f * weapon.kick;
    }

    void Update() {
        float dt = Time.deltaTime;
        Vector2 look = lookAction.ReadValue<Vector2>(); // sallanma
        swayPos = Vector3.Lerp(swayPos, Vector3.ClampMagnitude(new Vector3(-look.x, -look.y, 0f) * 0.0015f, 0.05f), dt * 10f);
        swayRot = Vector2.Lerp(swayRot, new Vector2(look.y, -look.x) * 0.08f, dt * 10f);

        Vector3 targetBob = Vector3.zero; // yürürken sekme
        float speed = new Vector2(controller.Velocity.x, controller.Velocity.z).magnitude;
        if (controller.IsGrounded && speed > 0.5f) {
            bobTime += dt * 9f * (speed / 5f);
            targetBob = new Vector3(Mathf.Cos(bobTime) * 0.012f, Mathf.Abs(Mathf.Sin(bobTime)) * 0.012f, 0f);
        }
        bob = Vector3.Lerp(bob, targetBob, dt * 10f);

        recoilPos = Vector3.Lerp(recoilPos, Vector3.zero, dt * 14f); // geri tepme toparlanır
        recoilPitch = Mathf.Lerp(recoilPitch, 0f, dt * 14f);
        transform.localPosition = basePos + swayPos + bob + recoilPos;
        transform.localRotation = baseRot * Quaternion.Euler(-recoilPitch + swayRot.x, swayRot.y, swayRot.y * 0.5f);
    }
}
