using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace GMS
{
    [Serializable]
    public class WeaponData
    {
        public float bulletDamage;
        public float bulletSpeed;
        public float bulletLifeTime;
        public float coolTime;
        public int key;
    }

    public abstract class Weapon : MonoBehaviour
    {
        [SerializeField] private float _coolTime = 0.15f;
        [HideInInspector] public bool isCoolTime;

        public WeaponData weaponData;
        public UnityEvent OnShootEvent;

        private float _startTime;




        public virtual void Shoot()
        {
            if (!isCoolTime) return;
            OnShootEvent?.Invoke();

            StartCoroutine(Cooling());
        }

        public IEnumerator Cooling()
        {
            _startTime = Time.time;
            isCoolTime = false;
            yield return new WaitForSeconds(_coolTime);
            isCoolTime = true;
        }




    }
}

