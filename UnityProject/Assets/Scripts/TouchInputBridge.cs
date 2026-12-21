using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class TouchInputBridge : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private LaserWeapon weapon;

        public void SetMovement(Vector2 input)
        {
            if (motor != null) motor.SetMoveInput(input);
        }

        public void SetLook(Vector2 delta)
        {
            if (motor != null) motor.SetLookInput(delta);
        }

        public void FirePressed()
        {
            if (weapon != null) weapon.Fire();
        }

        public void FireReleased() { }
    }
}