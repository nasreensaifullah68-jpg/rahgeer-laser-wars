using UnityEngine;

namespace Rahgeer.LaserWars
{
    public enum GameDifficulty { Easy, Normal, Hard }

    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }
        [SerializeField] private GameDifficulty difficulty = GameDifficulty.Normal;
        public int Score { get; private set; }
        public GameDifficulty Difficulty => difficulty;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetDifficulty(GameDifficulty value) => difficulty = value;
        public void AddScore(int amount) => Score = Mathf.Max(0, Score + amount);

        public float TargetSpeedMultiplier => difficulty == GameDifficulty.Easy ? 0.75f :
            difficulty == GameDifficulty.Hard ? 1.35f : 1f;
        public float IncomingDamageMultiplier => difficulty == GameDifficulty.Easy ? 0.7f :
            difficulty == GameDifficulty.Hard ? 1.4f : 1f;
    }
}