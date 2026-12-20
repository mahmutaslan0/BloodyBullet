using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Weapons
{
    /// <summary>Holds the player's weapons. Number keys switch, Attack fires the current one.</summary>
    public class WeaponInventory : MonoBehaviour
    {
        [SerializeField] Weapon[] weapons; // key 1 = first weapon

        InputAction attackAction;

        public Weapon Current { get; private set; }

        void Awake()
        {
            attackAction = InputSystem.actions.FindAction("Player/Attack", true);
            Select(0);
        }

        void Update()
        {
            for (int i = 0; i < weapons.Length; i++)
                if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame) Select(i);
            if (attackAction.IsPressed()) Current.TryFire();
        }

        public void Give(int slot)
        {
            weapons[slot].Owned = true;
            Select(slot);
        }

        void Select(int slot)
        {
            if (!weapons[slot].Owned) return;
            Current = weapons[slot];
            foreach (var w in weapons) w.gameObject.SetActive(w == Current);
        }
    }
}
