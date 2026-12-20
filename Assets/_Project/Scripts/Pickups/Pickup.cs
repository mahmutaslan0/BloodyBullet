using BloodyBullet.Level;
using UnityEngine;

namespace BloodyBullet.Pickups
{
    /// <summary>Spinning item collected by walking over it. Subclasses give their reward, then call base.OnPlayer().</summary>
    public abstract class Pickup : PlayerTrigger
    {
        void Update() => transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }
}
