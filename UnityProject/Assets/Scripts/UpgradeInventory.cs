using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rahgeer.LaserWars
{
    public enum MaterialType { Alloy, EnergyCell, Circuit, Crystal }

    [Serializable]
    public sealed class MaterialStack
    {
        public MaterialType Type;
        public int Amount;
    }

    public sealed class UpgradeInventory : MonoBehaviour
    {
        [SerializeField] private List<MaterialStack> materials = new List<MaterialStack>();
        private readonly Dictionary<string, int> levels = new Dictionary<string, int>();

        public int GetAmount(MaterialType type)
        {
            var stack = materials.Find(x => x.Type == type);
            return stack == null ? 0 : stack.Amount;
        }

        public void Add(MaterialType type, int amount)
        {
            var stack = materials.Find(x => x.Type == type);
            if (stack == null) { stack = new MaterialStack { Type = type }; materials.Add(stack); }
            stack.Amount = Mathf.Max(0, stack.Amount + amount);
        }

        public bool TrySpend(MaterialType type, int amount)
        {
            if (amount < 0 || GetAmount(type) < amount) return false;
            Add(type, -amount);
            return true;
        }

        public int GetUpgradeLevel(string key) => levels.TryGetValue(key, out int value) ? value : 0;

        public bool TryUpgrade(string key, MaterialType costType, int cost)
        {
            if (!TrySpend(costType, cost)) return false;
            levels[key] = GetUpgradeLevel(key) + 1;
            return true;
        }
    }
}