using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class TargetMover : MonoBehaviour
    {
        [SerializeField] private Vector3 localAxis = Vector3.right;
        [SerializeField] private float distance = 1.5f;
        [SerializeField] private float speed = 1f;
        private Vector3 startPosition;

        private void Start() => startPosition = transform.localPosition;

        private void Update()
        {
            float multiplier = GameSession.Instance != null ? GameSession.Instance.TargetSpeedMultiplier : 1f;
            float offset = Mathf.Sin(Time.time * speed * multiplier) * distance;
            transform.localPosition = startPosition + localAxis.normalized * offset;
        }
    }
}