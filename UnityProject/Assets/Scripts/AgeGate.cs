using UnityEngine;
using UnityEngine.Events;

namespace Rahgeer.LaserWars
{
    public sealed class AgeGate : MonoBehaviour
    {
        private const string AcceptedKey = "RahgeerLaserWars.Age18Accepted";
        public UnityEvent OnAdultAccepted;
        public UnityEvent OnUnderageBlocked;

        public bool HasAccepted => PlayerPrefs.GetInt(AcceptedKey, 0) == 1;

        public void Accept18Plus()
        {
            PlayerPrefs.SetInt(AcceptedKey, 1);
            PlayerPrefs.Save();
            OnAdultAccepted?.Invoke();
        }

        public void DeclineUnder18()
        {
            PlayerPrefs.SetInt(AcceptedKey, 0);
            PlayerPrefs.Save();
            OnUnderageBlocked?.Invoke();
        }

        public void ResetAgeGate()
        {
            PlayerPrefs.DeleteKey(AcceptedKey);
            PlayerPrefs.Save();
        }
    }
}