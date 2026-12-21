using UnityEngine;

namespace Rahgeer.LaserWars
{
    // This is a fictional in-game avatar, not a scan or live video of a real person.
    // Its hit reactions must remain entirely within the game simulation.
    public sealed class VirtualAvatar : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform phoneOrControllerHand;
        [SerializeField] private Transform blasterHand;

        public void SetMoving(bool moving)
        {
            if (animator != null) animator.SetBool("Moving", moving);
        }

        public void PlayFire()
        {
            if (animator != null) animator.SetTrigger("Fire");
        }

        public void PlayVirtualHit()
        {
            if (animator != null) animator.SetTrigger("VirtualHit");
        }

        public void SetHeldDeviceVisible(bool visible)
        {
            if (phoneOrControllerHand != null) phoneOrControllerHand.gameObject.SetActive(visible);
        }

        public void SetBlasterVisible(bool visible)
        {
            if (blasterHand != null) blasterHand.gameObject.SetActive(visible);
        }
    }
}