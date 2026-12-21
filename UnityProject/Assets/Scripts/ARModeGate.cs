using UnityEngine;
using UnityEngine.Events;

namespace Rahgeer.LaserWars
{
    public sealed class ARModeGate : MonoBehaviour
    {
        public UnityEvent OnARSupported;
        public UnityEvent OnARUnavailable;

        // This is a basic platform gate only. Add AR Foundation session checks
        // and ARCore availability/install checks in the configured AR scene.
        public void CheckARMode()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Do not infer ARCore certification from camera availability.
            OnARUnavailable?.Invoke();
#else
            OnARUnavailable?.Invoke();
#endif
        }
    }
}