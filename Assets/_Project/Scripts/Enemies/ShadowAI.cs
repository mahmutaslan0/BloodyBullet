// Gölge: hızlı yakın dövüşçü; saldırana ya da vurulana kadar yarı görünmez.
public class ShadowAI : MeleeEnemyAI {
    protected override void Start() {
        base.Start();
        OnEnter(state);
    }

    protected override void OnEnter(State next) {
        base.OnEnter(next);
        GetComponent<EnemyVisuals>().Fade = next is State.Attack or State.Stunned ? 0f : 0.5f;
    }
}
