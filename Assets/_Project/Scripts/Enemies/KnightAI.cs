namespace BloodyBullet.Enemies
{
    /// <summary>Zırhlı Şövalye: a slow, heavy melee enemy that bullets cannot stagger.</summary>
    public class KnightAI : MeleeEnemyAI
    {
        protected override bool Staggers => false;
    }
}
