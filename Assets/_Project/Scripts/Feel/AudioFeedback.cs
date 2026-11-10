using BloodyBullet.Core;
using BloodyBullet.Enemies;
using BloodyBullet.Level;
using BloodyBullet.Pickups;
using BloodyBullet.Player;
using BloodyBullet.Weapons;
using UnityEngine;

namespace BloodyBullet.Feel
{
    /// <summary>
    /// Plays sound effects for gameplay events. Every slot takes several clips and picks one
    /// at random with slight pitch variation, so repeated sounds do not feel robotic.
    /// Empty slots are simply skipped, so the game runs before the sounds are added.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioFeedback : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] BloodResource blood;
        [SerializeField] BloodGun gun;
        [SerializeField] ExecuteAbility execute;
        [SerializeField] BloodVignette vignette;

        [Header("Player")]
        [SerializeField] AudioClip[] shoot;
        [SerializeField] AudioClip[] dryFire;
        [SerializeField] AudioClip[] playerHurt;
        [SerializeField] AudioClip[] execution;
        [SerializeField] AudioClip[] orbCollect;
        [SerializeField] AudioClip[] heartbeat;

        [Header("Level")]
        [SerializeField] AudioClip[] altarUse;
        [SerializeField] AudioClip[] levelComplete;

        [Header("Impacts")]
        [SerializeField] AudioClip[] fleshHit;
        [SerializeField] AudioClip[] surfaceHit;

        [Header("Enemies (3D, at the enemy)")]
        [SerializeField] AudioClip[] enemyDeath;

        [Header("Mix")]
        [SerializeField, Range(0f, 0.3f)] float pitchJitter = 0.08f;
        [SerializeField, Range(0f, 1f)] float shootVolume = 0.7f;

        AudioSource source;

        void Awake() => source = GetComponent<AudioSource>();

        void OnEnable()
        {
            if (gun != null) { gun.Fired += OnFired; gun.DryFired += OnDryFired; }
            if (blood != null) blood.Damaged += OnHurt;
            if (execute != null) execute.Executed += OnExecuted;
            if (vignette != null) vignette.Beat += OnBeat;
            BloodOrb.Collected += OnOrb;
            EnemyHealth.AnyDied += OnEnemyDied;
            BloodAltar.AnyUsed += OnAltarUsed;
            LevelExit.Reached += OnLevelComplete;
        }

        void OnDisable()
        {
            if (gun != null) { gun.Fired -= OnFired; gun.DryFired -= OnDryFired; }
            if (blood != null) blood.Damaged -= OnHurt;
            if (execute != null) execute.Executed -= OnExecuted;
            if (vignette != null) vignette.Beat -= OnBeat;
            BloodOrb.Collected -= OnOrb;
            EnemyHealth.AnyDied -= OnEnemyDied;
            BloodAltar.AnyUsed -= OnAltarUsed;
            LevelExit.Reached -= OnLevelComplete;
        }

        void OnAltarUsed(BloodAltar altar) => Play(altarUse);
        void OnLevelComplete(LevelExit exit) => Play(levelComplete);

        void OnFired(RaycastHit hit, bool didHit)
        {
            Play(shoot, shootVolume);
            if (!didHit) return;
            bool flesh = hit.collider.GetComponentInParent<IDamageable>() != null;
            Play(flesh ? fleshHit : surfaceHit, 0.6f);
        }

        float nextDryFire;
        void OnDryFired()
        {
            if (Time.time < nextDryFire) return; // the trigger is held, do not spam
            nextDryFire = Time.time + 0.25f;
            Play(dryFire);
        }

        void OnHurt(float amount) => Play(playerHurt);
        void OnExecuted(EnemyHealth target) => Play(execution);
        void OnOrb(BloodOrb orb) => Play(orbCollect, 0.5f);
        void OnBeat() => Play(heartbeat, 0.4f + 0.6f * vignette.LowBlood);

        void OnEnemyDied(EnemyHealth enemy)
        {
            var clip = Pick(enemyDeath);
            if (clip != null) AudioSource.PlayClipAtPoint(clip, enemy.transform.position);
        }

        void Play(AudioClip[] set, float volume = 1f)
        {
            var clip = Pick(set);
            if (clip == null) return;
            source.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            source.PlayOneShot(clip, volume);
        }

        static AudioClip Pick(AudioClip[] set) =>
            set == null || set.Length == 0 ? null : set[Random.Range(0, set.Length)];
    }
}
