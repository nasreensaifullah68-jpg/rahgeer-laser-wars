using UnityEngine;

namespace Rahgeer.LaserWars
{
    public enum MatchDifficulty { Easy, Normal, Hard }

    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }
        [SerializeField] private MatchDifficulty difficulty = MatchDifficulty.Normal;
        public int LocalPracticeScore { get; private set; }
        public float TargetSpeedMultiplier => difficulty == MatchDifficulty.Easy ? 0.8f : difficulty == MatchDifficulty.Hard ? 1.35f : 1f;
        public float IncomingDamageMultiplier => difficulty == MatchDifficulty.Easy ? 0.8f : difficulty == MatchDifficulty.Hard ? 1.25f : 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetDifficulty(int value) => difficulty = (MatchDifficulty)Mathf.Clamp(value, 0, 2);
        public void AddScore(int amount) => LocalPracticeScore += Mathf.Max(0, amount);
        public void ResetLocalPracticeScore() => LocalPracticeScore = 0;
    }
}