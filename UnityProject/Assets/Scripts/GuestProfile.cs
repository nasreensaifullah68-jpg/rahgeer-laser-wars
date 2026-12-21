using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class GuestProfile : MonoBehaviour
    {
        private const string NameKey = "RahgeerLaserWars.GuestName";
        public string PlayerName { get; private set; } = "Player";

        private void Awake()
        {
            PlayerName = PlayerPrefs.GetString(NameKey, "Player");
        }

        public void SetPlayerName(string value)
        {
            string cleaned = string.IsNullOrWhiteSpace(value) ? "Player" : value.Trim();
            if (cleaned.Length > 16) cleaned = cleaned.Substring(0, 16);
            PlayerName = cleaned;
            PlayerPrefs.SetString(NameKey, PlayerName);
            PlayerPrefs.Save();
        }
    }
}