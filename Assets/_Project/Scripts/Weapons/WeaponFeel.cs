using BloodyBullet.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Weapons
{
    /// <summary>
    /// Procedural first-person weapon motion: mouse sway, walk bob and a recoil kick on every shot.
    /// Put it on the weapon holder under the camera.
    /// </summary>
    public class WeaponFeel : MonoBehaviour
    {
        [SerializeField] FPSController controller;
        [SerializeField] BloodGun gun;

        [Header("Sway")]
        [SerializeField] float swayAmount = 0.0015f;
        [SerializeField] float maxSway = 0.05f;
        [SerializeField] float swayRotation = 0.08f;
        [SerializeField] float swaySmoothing = 10f;

        [Header("Bob")]
        [SerializeField] float bobFrequency = 9f;
        [SerializeField] float bobAmplitude = 0.012f;

        [Header("Recoil")]
        [SerializeField] float kickBack = 0.06f;
        [SerializeField] float kickPitch = 8f;
        [SerializeField] float recoilReturn = 14f;

        InputAction lookAction;
        Vector3 basePos, swayPos, bob, recoilPos;
        Quaternion baseRot;
        Vector2 swayRot;
        float recoilPitch, bobTime;

        void Awake()
        {
            basePos = transform.localPosition;
            baseRot = transform.localRotation;
            lookAction = InputSystem.actions.FindAction("Player/Look", true);
        }

        void OnEnable() { if (gun != null) gun.Fired += OnFired; }
        void OnDisable() { if (gun != null) gun.Fired -= OnFired; }

        void OnFired(RaycastHit hit, bool didHit)
        {
            recoilPos += Vector3.back * kickBack;
            recoilPitch += kickPitch;
        }

        void Update()
        {
            float dt = Time.deltaTime;

            Vector2 look = lookAction.ReadValue<Vector2>();
            Vector3 targetSway = Vector3.ClampMagnitude(new Vector3(-look.x, -look.y, 0f) * swayAmount, maxSway);
            swayPos = Vector3.Lerp(swayPos, targetSway, dt * swaySmoothing);
            swayRot = Vector2.Lerp(swayRot, new Vector2(look.y, -look.x) * swayRotation, dt * swaySmoothing);

            Vector3 targetBob = Vector3.zero;
            if (controller != null && controller.IsGrounded)
            {
                Vector3 v = controller.Velocity;
                float speed = new Vector2(v.x, v.z).magnitude;
                if (speed > 0.5f)
                {
                    bobTime += dt * bobFrequency * (speed / 5f);
                    targetBob = new Vector3(Mathf.Cos(bobTime) * bobAmplitude, Mathf.Abs(Mathf.Sin(bobTime)) * bobAmplitude, 0f);
                }
            }
            bob = Vector3.Lerp(bob, targetBob, dt * 10f);

            recoilPos = Vector3.Lerp(recoilPos, Vector3.zero, dt * recoilReturn);
            recoilPitch = Mathf.Lerp(recoilPitch, 0f, dt * recoilReturn);

            transform.localPosition = basePos + swayPos + bob + recoilPos;
            transform.localRotation = baseRot * Quaternion.Euler(-recoilPitch + swayRot.x, swayRot.y, swayRot.y * 0.5f);
        }
    }
}
