using UnityEngine;

namespace BloodyBullet.Weapons
{
    /// <summary>Short-lived line from the muzzle to the hit point that thins out and disappears.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class BulletTracer : MonoBehaviour
    {
        [SerializeField] float duration = 0.07f;

        LineRenderer line;
        float startWidth, age;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            startWidth = line.widthMultiplier;
        }

        public void Show(Vector3 from, Vector3 to)
        {
            line.positionCount = 2;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }

        void Update()
        {
            age += Time.deltaTime;
            line.widthMultiplier = startWidth * Mathf.Clamp01(1f - age / duration);
            if (age >= duration) Destroy(gameObject);
        }
    }
}
