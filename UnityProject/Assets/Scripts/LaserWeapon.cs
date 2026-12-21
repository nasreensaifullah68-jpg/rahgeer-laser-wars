using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class LaserWeapon : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private LaserProjectile projectilePrefab;
        [SerializeField] private float shotsPerSecond = 4f;
        private float nextShotTime;

        public void Fire()
        {
            if (Time.time < nextShotTime || muzzle == null || projectilePrefab == null) return;
            nextShotTime = Time.time + 1f / Mathf.Max(0.2f, shotsPerSecond);
            Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        }
    }
}