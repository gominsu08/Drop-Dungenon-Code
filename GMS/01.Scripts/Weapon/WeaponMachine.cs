using System.Collections.Generic;
using UnityEngine;

namespace GMS
{
    public class WeaponMachine : MonoBehaviour
    {
        public Dictionary<int, Weapon> WeaponDictionary = new Dictionary<int, Weapon>();


        private void Awake()
        {
            
        }

        public void AddWeapon(int key)
        {
            if (WeaponDictionary.TryGetValue(key, out Weapon weapon))
            {

            }
        }

        public void ChangeWeapon(int key)
        {

        }
    }
}