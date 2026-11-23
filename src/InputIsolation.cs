using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace WitchGrab
{
    public sealed class InputIsolation
    {
        private sealed class Lease
        {
            public InputAction Action;
            public InputBinding? Before;
            public InputBinding? Applied;
            public bool HasMouse;
        }

        private static readonly InputBinding MouseOnly = new InputBinding { path = "<Mouse>/*" };
        private static readonly InputBinding Blocked = new InputBinding { path = "<WitchGrabBlocked>/*" };
        private readonly List<Lease> leases = new List<Lease>();
        private InputActionAsset owner;
        private bool? previousInside;

        public void Apply(PlayerInput player, bool inside)
        {
            InputActionAsset actions = player ? player.actions : null;
            if (actions != owner)
            {
                Release();
                owner = actions;
                if (owner) CaptureBindings();
            }
            if (!owner || previousInside == inside) return;

            previousInside = inside;
            foreach (Lease lease in leases)
            {
                InputBinding? current = lease.Action.bindingMask;
                // Respect changes made by the game or another mod during an open panel.
                if (!Nullable.Equals(current, lease.Applied ?? lease.Before)) continue;
                InputBinding requested = !inside && lease.HasMouse && !lease.Before.HasValue
                    ? MouseOnly : Blocked;
                if (current.HasValue && current.Value.Equals(requested)) continue;
                lease.Action.bindingMask = requested;
                lease.Applied = lease.Action.bindingMask;
            }
        }

        private void CaptureBindings()
        {
            foreach (InputAction action in owner)
            {
                bool keyboard = false, mouse = false;
                foreach (InputBinding binding in action.bindings)
                {
                    string path = binding.effectivePath ?? "";
                    keyboard |= path.IndexOf("<Keyboard>", StringComparison.OrdinalIgnoreCase) >= 0;
                    mouse |= path.IndexOf("<Mouse>", StringComparison.OrdinalIgnoreCase) >= 0;
                }
                if (keyboard || mouse)
                    leases.Add(new Lease { Action = action, Before = action.bindingMask, HasMouse = mouse });
            }
        }

        public void Release()
        {
            foreach (Lease lease in leases)
                if (lease.Applied.HasValue && Nullable.Equals(lease.Action.bindingMask, lease.Applied))
                    lease.Action.bindingMask = lease.Before;
            leases.Clear();
            owner = null;
            previousInside = null;
        }
    }
}
