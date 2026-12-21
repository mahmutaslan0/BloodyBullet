using System;
using UnityEngine;
using UnityEngine.InputSystem;

// E tuşu: önündeki, canı azalmış düşmanı infaz eder ve kanını emer.
public class ExecuteAbility : MonoBehaviour {
    const float Range = 2.6f, MaxAngle = 60f, BloodGain = 25f;
    [SerializeField] BloodResource blood;
    [SerializeField] Transform view;
    readonly Collider[] buffer = new Collider[16];
    InputAction interactAction;

    public EnemyHealth CurrentTarget { get; private set; } // HUD'daki "[E] İNFAZ ET" yazısı için
    public event Action Executed;

    void Awake() => interactAction = InputSystem.actions.FindAction("Player/Interact", true);

    void Update() {
        CurrentTarget = FindTarget();
        if (CurrentTarget == null || !interactAction.WasPressedThisFrame()) return;
        CurrentTarget.Execute();
        blood.Gain(BloodGain);
        Executed?.Invoke();
    }

    // Menzildeki infaz edilebilir düşmanlardan bakış açısında olan en yakını.
    EnemyHealth FindTarget() {
        int count = Physics.OverlapSphereNonAlloc(view.position, Range, buffer, ~0, QueryTriggerInteraction.Ignore);
        EnemyHealth best = null;
        float bestDist = float.MaxValue;
        for (int i = 0; i < count; i++) {
            var enemy = buffer[i].GetComponentInParent<EnemyHealth>();
            if (enemy == null || !enemy.IsExecutable || !InView(view, enemy.transform.position, MaxAngle)) continue;
            float d = Vector3.ProjectOnPlane(enemy.transform.position - view.position, Vector3.up).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = enemy; }
        }
        return best;
    }

    // Nokta, bakış yönünden yatayda en fazla maxAngle derece mi sapıyor? Sunak da kullanır.
    public static bool InView(Transform view, Vector3 point, float maxAngle) =>
        Vector3.Angle(Vector3.ProjectOnPlane(view.forward, Vector3.up), Vector3.ProjectOnPlane(point - view.position, Vector3.up)) <= maxAngle;
}
