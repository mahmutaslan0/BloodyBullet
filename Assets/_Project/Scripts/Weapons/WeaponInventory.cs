using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodyBullet.Weapons
{
    /// <summary>Holds the player's weapons. Number keys switch, Attack fires the current one.</summary>
    public class WeaponInventory : MonoBehaviour
    {
        [SerializeField] Weapon[] weapons; // key 1 = first weapon

        InputAction attackAction;
        Weapon current;

        void Awake()
        {
            attackAction = InputSystem.actions.FindAction("Player/Attack", true);
            Select(0);
        }

        void Update()
        {
            for (int i = 0; i < weapons.Length; i++)
                if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame) Select(i);
            if (attackAction.IsPressed()) current.TryFire();
        }

        public void Give(int slot)
        {
            weapons[slot].Owned = true;
            Select(slot);
        }

        void Select(int slot)
        {
            if (!weapons[slot].Owned) return;
            current = weapons[slot];
            foreach (var w in weapons) w.gameObject.SetActive(w == current);
        }
    }
}
