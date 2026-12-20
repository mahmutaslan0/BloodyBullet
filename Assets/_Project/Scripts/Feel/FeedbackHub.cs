using System.Collections;
using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.Player;
using BloodyBullet.Weapons;
using Unity.Cinemachine;
using UnityEngine;

namespace BloodyBullet.Feel
{
    /// <summary>
    /// Single place for screen-level juice: Cinemachine impulse shake, hitstop and FOV kicks.
    /// Listens to gameplay events so gameplay code never has to know about feedback.
    /// </summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class FeedbackHub : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] CinemachineCamera vcam;
        [SerializeField] BloodResource blood;
        [SerializeField] ExecuteAbility execute;
        [SerializeField] FPSController controller;

        [Header("Shoot")]
        [SerializeField] float shootShake = 0.08f;
        [SerializeField] float shootRecoilPitch = 1.2f;
        [SerializeField] float shootRecoilYaw = 0.4f;
        [SerializeField] float shootFovKick = 1.5f;

        [Header("Hurt")]
        [SerializeField] float hurtShake = 0.45f;
        [SerializeField] float hurtHitstop = 0.03f;

        [Header("Execute")]
        [SerializeField] float executeShake = 0.7f;
        [SerializeField] float executeHitstop = 0.09f;
        [SerializeField] float executeFovKick = -8f;

        [Header("Enemy death")]
        [SerializeField] float enemyDeathShake = 0.2f;
        [SerializeField] float explosionShake = 0.8f;

        [Header("FOV")]
        [SerializeField] float fovRecoverySpeed = 30f;

        CinemachineImpulseSource impulse;
        float baseFov, fovOffset;
        Coroutine hitstopRoutine;

        void Awake()
        {
            impulse = GetComponent<CinemachineImpulseSource>();
            if (vcam != null) baseFov = vcam.Lens.FieldOfView;
        }

        void OnEnable()
        {
            Weapon.Fired += OnFired;
            if (blood != null) blood.Damaged += OnHurt;
            if (execute != null) execute.Executed += OnExecuted;
            EnemyHealth.AnyDied += OnEnemyDied;
            BloodBarrel.Exploded += OnExploded;
        }

        void OnDisable()
        {
            Weapon.Fired -= OnFired;
            if (blood != null) blood.Damaged -= OnHurt;
            if (execute != null) execute.Executed -= OnExecuted;
            EnemyHealth.AnyDied -= OnEnemyDied;
            BloodBarrel.Exploded -= OnExploded;
            Time.timeScale = 1f;
        }

        void Update()
        {
            fovOffset = Mathf.MoveTowards(fovOffset, 0f, fovRecoverySpeed * Time.unscaledDeltaTime);
            if (vcam == null) return;
            var lens = vcam.Lens;
            lens.FieldOfView = baseFov + fovOffset;
            vcam.Lens = lens;
        }

        // ---------- Public API ----------

        public void Shake(float force)
        {
            if (force <= 0f) return;
            impulse.GenerateImpulseWithVelocity(Random.onUnitSphere * force);
        }

        public void FovKick(float degrees) => fovOffset = Mathf.Clamp(fovOffset + degrees, -20f, 20f);

        public void Hitstop(float duration, float timeScale = 0.05f)
        {
            if (duration <= 0f) return;
            if (hitstopRoutine != null) StopCoroutine(hitstopRoutine);
            hitstopRoutine = StartCoroutine(HitstopRoutine(duration, timeScale));
        }

        IEnumerator HitstopRoutine(float duration, float timeScale)
        {
            Time.timeScale = timeScale;
            yield return new WaitForSecondsRealtime(duration);
            if (Time.timeScale > 0f) Time.timeScale = 1f; // stay paused if the pause menu opened meanwhile
            hitstopRoutine = null;
        }

        // ---------- Event handlers ----------

        void OnFired(WeaponData weapon, bool hitEnemy)
        {
            Shake(shootShake * weapon.kick);
            FovKick(shootFovKick * weapon.kick);
            if (controller != null) controller.AddRecoil(shootRecoilPitch * weapon.kick, shootRecoilYaw * weapon.kick);
        }

        void OnHurt(float amount)
        {
            Shake(hurtShake);
            Hitstop(hurtHitstop);
        }

        void OnExecuted(EnemyHealth target)
        {
            Shake(executeShake);
            Hitstop(executeHitstop);
            FovKick(executeFovKick);
        }

        void OnEnemyDied(EnemyHealth enemy) => Shake(enemyDeathShake);
        void OnExploded() => Shake(explosionShake);
    }
}
