using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class SupplyCrate : MonoBehaviour
    {
        [SerializeField] private MaterialType rewardType = MaterialType.Alloy;
        [SerializeField] private int rewardAmount = 3;
        private bool opened;

        public bool TryOpen(UpgradeInventory inventory)
        {
            if (opened || inventory == null) return false;
            opened = true;
            inventory.Add(rewardType, rewardAmount);
            gameObject.SetActive(false);
            return true;
        }
    }
}