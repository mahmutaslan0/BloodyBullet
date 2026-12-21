using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Tek kullanımlık kan sunağı: yakından bakıp E'ye basınca kanı doldurur.
// İnfaz önceliklidir; kan zaten doluysa kullanılmaz, böylece boşa gitmez.
public class BloodAltar : MonoBehaviour {
    public const float BloodAmount = 60f;
    const float UseRange = 2.4f, MaxAngle = 45f, FadeDuration = 0.6f;
    [SerializeField] Transform bowl;
    [SerializeField] Light glowLight;

    public static BloodAltar Focused { get; private set; } // oyuncunun baktığı sunak, HUD yazısı için
    public static event Action AnyUsed;
    public bool PlayerIsFull => blood.Normalized >= 0.999f;

    BloodResource blood;
    ExecuteAbility execute;
    Transform view;
    InputAction interactAction;
    Vector3 bowlScale;
    float lightIntensity, fadeT;
    bool used;

    void Awake() {
        interactAction = InputSystem.actions.FindAction("Player/Interact", true);
        bowlScale = bowl.localScale;
        lightIntensity = glowLight.intensity;
    }

    void Start() { // ana menüde oyuncu yok: blood ve execute boş kalır, sunak sadece dekor olur
        blood = FindAnyObjectByType<BloodResource>();
        execute = FindAnyObjectByType<ExecuteAbility>();
        if (Camera.main != null) view = Camera.main.transform;
    }

    void OnDisable() {
        if (Focused == this) Focused = null;
    }

    void Update() {
        if (used) { Fade(); return; }
        bool focused = CanInteract();
        if (focused) Focused = this;
        else if (Focused == this) Focused = null;
        bool executing = execute != null && execute.CurrentTarget != null;
        if (focused && !executing && !PlayerIsFull && interactAction.WasPressedThisFrame()) Use();
    }

    bool CanInteract() {
        if (blood == null || view == null || blood.IsEmpty) return false;
        Vector3 to = Vector3.ProjectOnPlane(transform.position - view.position, Vector3.up);
        return to.sqrMagnitude <= UseRange * UseRange && (to.sqrMagnitude < 0.01f || ExecuteAbility.InView(view, transform.position, MaxAngle));
    }

    void Use() {
        used = true;
        if (Focused == this) Focused = null;
        blood.Gain(BloodAmount);
        AnyUsed?.Invoke();
    }

    void Fade() { // kullanıldıktan sonra kase çöker, ışık söner
        if (fadeT >= 1f) return;
        fadeT = Mathf.Min(1f, fadeT + Time.deltaTime / FadeDuration);
        bowl.localScale = new Vector3(bowlScale.x, bowlScale.y * (1f - fadeT), bowlScale.z);
        glowLight.intensity = lightIntensity * (1f - fadeT);
        if (fadeT >= 1f) bowl.gameObject.SetActive(false);
    }
}
