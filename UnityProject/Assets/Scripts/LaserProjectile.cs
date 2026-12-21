using UnityEngine;

namespace Rahgeer.LaserWars
{
    [RequireComponent(typeof(Collider))]
    public sealed class LaserProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 32f;
        [SerializeField] private float lifetime = 2f;
        [SerializeField] private int damage = 1;

        private void Start() => Destroy(gameObject, lifetime);
        private void Update() => transform.position += transform.forward * (speed * Time.deltaTime);

        private void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponentInParent<TargetHealth>();
            if (target != null) target.ApplyHit(damage);
            if (target != null || !other.isTrigger) Destroy(gameObject);
        }
    }
}