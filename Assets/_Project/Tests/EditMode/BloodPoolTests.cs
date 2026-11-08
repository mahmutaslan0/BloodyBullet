using BloodyBullet.Core;
using NUnit.Framework;

namespace BloodyBullet.Tests
{
    public class BloodPoolTests
    {
        [Test]
        public void Spend_WithEnoughBlood_ReducesAndReturnsTrue()
        {
            var pool = new BloodPool(100f, 100f);
            Assert.IsTrue(pool.TrySpend(4f));
            Assert.AreEqual(96f, pool.Current, 0.001f);
        }

        [Test]
        public void Spend_WithoutEnoughBlood_FailsAndKeepsValue()
        {
            var pool = new BloodPool(100f, 3f);
            Assert.IsFalse(pool.TrySpend(4f));
            Assert.AreEqual(3f, pool.Current, 0.001f);
        }

        [Test]
        public void Gain_IsClampedToMax()
        {
            var pool = new BloodPool(100f, 90f);
            pool.Gain(25f);
            Assert.AreEqual(100f, pool.Current, 0.001f);
        }

        [Test]
        public void Changed_ReportsActualClampedDelta()
        {
            var pool = new BloodPool(100f, 90f);
            float reported = 0f;
            pool.Changed += (_, delta) => reported = delta;
            pool.Gain(25f);
            Assert.AreEqual(10f, reported, 0.001f);
        }

        [Test]
        public void Damage_ToZero_RaisesDepletedOnce()
        {
            var pool = new BloodPool(100f, 10f);
            int count = 0;
            pool.Depleted += () => count++;
            pool.TakeDamage(50f);
            pool.TakeDamage(50f);
            Assert.AreEqual(1, count);
            Assert.IsTrue(pool.IsDepleted);
        }

        [Test]
        public void Gain_AfterDepleted_DoesNothing()
        {
            var pool = new BloodPool(100f, 5f);
            pool.TakeDamage(5f);
            pool.Gain(30f);
            Assert.AreEqual(0f, pool.Current, 0.001f);
        }
    }
}
