using UnityEngine;

// Namludan isabet noktasına kısa ömürlü çizgi; incelerek kaybolur.
[RequireComponent(typeof(LineRenderer))]
public class BulletTracer : MonoBehaviour {
    const float Duration = 0.07f;
    LineRenderer line;
    float startWidth, age;

    void Awake() {
        line = GetComponent<LineRenderer>();
        startWidth = line.widthMultiplier;
    }

    public void Show(Vector3 from, Vector3 to) {
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
    }

    void Update() {
        age += Time.deltaTime;
        line.widthMultiplier = startWidth * Mathf.Clamp01(1f - age / Duration);
        if (age >= Duration) Destroy(gameObject);
    }
}
