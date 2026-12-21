using UnityEngine;

namespace Rahgeer.LaserWars
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private Transform viewCamera;
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float lookSensitivity = 2f;
        [SerializeField] private float gravity = -18f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private Vector2 lookInput;
        private float pitch;

        private void Awake() => controller = GetComponent<CharacterController>();

        // Connect these setters to the on-screen joystick and look drag area.
        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetLookInput(Vector2 value) => lookInput = value;

        private void Update()
        {
            Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
            controller.Move(move * moveSpeed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);

            if (viewCamera != null)
            {
                transform.Rotate(Vector3.up, lookInput.x * lookSensitivity);
                pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, -75f, 75f);
                viewCamera.localEulerAngles = new Vector3(pitch, 0, 0);
            }
        }
    }
}