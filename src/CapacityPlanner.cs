using System;
using System.Collections.Generic;
using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using SunnySideUp;

namespace WitchGrab
{
    // Read-only planning: never instantiate/register an item before checking capacity.
    public static class CapacityPlanner
    {
        public sealed class Allocation
        {
            public ItemStack Stack;
            public int Amount;
        }

        public static bool TryPlan(ItemDefinition definition, int count,
            out List<Allocation> allocations, out string reason)
        {
            allocations = new List<Allocation>();
            reason = "";
            if (count != 1 && count != 10) { reason = "Invalid quantity"; return false; }
            var inventory = InventoryUtility.PlayerInventory;
            var unlocked = InventoryUtility.InventoryUnlockedSlotsController;
            var collection = inventory == null ? null : inventory.MainItemCollection as FixedSizeItemCollection;
            if (collection == null || unlocked == null || definition == null || definition.DefaultItem == null)
            { reason = "Inventory unavailable"; return false; }
            // Unique/mutable instances need a separate, verified identity-aware transaction path.
            if (definition.IsUnique || definition.IsMutable)
            { reason = "Instance-specific item requires additional validation"; return false; }
            int limit;
            if (!InventoryUtility.TryGetMaxStackSize(collection, definition, out limit) || limit < 1)
            { reason = "Unknown stack restriction"; return false; }
            var stacks = collection.GetAllItemStacks();
            int length = Math.Min(stacks.Count, unlocked.UnlockedSlotsCount);
            bool empty = false;
            for (int i = 0; i < length; i++)
                if (stacks[i].Item == null && stacks[i].Amount == 0) empty = true;
            if (!empty) { reason = "No unlocked empty slot"; return false; }
            int remaining = count;
            // Native rule compares item IDs, not only definitions.
            Item item = definition.DefaultItem;
            for (int pass = 0; pass < 2 && remaining > 0; pass++)
            for (int i = 0; i < length && remaining > 0; i++)
            {
                ItemStack stack = stacks[i];
                bool vacant = stack.Item == null;
                if (vacant != (pass == 1)) continue;
                if (!vacant && stack.Item.ID != item.ID) continue;
                int request = Math.Min(remaining, Math.Max(0, limit - stack.Amount));
                if (request == 0) continue;
                var proposed = new ItemInfo(new ItemAmount(item, request), collection, stack);
                var allowed = collection.CanAddItem(proposed);
                int accepted = allowed.HasValue ? Math.Min(request, allowed.Value.Amount) : 0;
                if (accepted <= 0) continue;
                allocations.Add(new Allocation { Stack = stack, Amount = accepted });
                remaining -= accepted;
            }
            if (remaining != 0)
            {
                allocations.Clear();
                reason = "The entire request cannot fit";
                return false;
            }
            return true;
        }
    }
}
