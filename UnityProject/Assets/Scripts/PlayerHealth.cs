using UnityEngine;
using UnityEngine.Events;

namespace Rahgeer.LaserWars
{
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maximumHealth = 100;
        public int CurrentHealth { get; private set; }
        public UnityEvent<int, int> OnHealthChanged;
        public UnityEvent OnDefeated;

        private void Awake() => CurrentHealth = maximumHealth;

        public void TakeDamage(int amount)
        {
            float multiplier = GameSession.Instance != null ? GameSession.Instance.IncomingDamageMultiplier : 1f;
            CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.CeilToInt(Mathf.Max(1, amount) * multiplier));
            OnHealthChanged?.Invoke(CurrentHealth, maximumHealth);
            if (CurrentHealth == 0) OnDefeated?.Invoke();
        }

        public void RestoreHealth(int amount)
        {
            CurrentHealth = Mathf.Min(maximumHealth, CurrentHealth + Mathf.Max(0, amount));
            OnHealthChanged?.Invoke(CurrentHealth, maximumHealth);
        }
    }
}