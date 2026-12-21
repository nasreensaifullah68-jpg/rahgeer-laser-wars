using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class TargetHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private int scoreValue = 100;
        private int health;

        private void OnEnable() => health = Mathf.Max(1, maxHealth);

        public void ApplyHit(int damage)
        {
            health -= Mathf.Max(1, damage);
            if (health > 0) return;
            GameSession.Instance?.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}