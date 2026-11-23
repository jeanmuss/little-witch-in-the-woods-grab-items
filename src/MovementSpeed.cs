using UnityEngine;
namespace WitchGrab
{
    public static class MovementSpeed
    {
        private static readonly float[] Multipliers = { 1f, 1.5f, 2f };
        private const string Preference = "WitchGrab.WalkSpeed";
        public static int Selection { get; private set; }

        public static void Load() => Selection = Mathf.Clamp(PlayerPrefs.GetInt(Preference), 0, 2);

        public static void Select(int index)
        {
            if (index == Selection || index < 0 || index >= Multipliers.Length) return;
            Selection = index;
            PlayerPrefs.SetInt(Preference, index);
            PlayerPrefs.Save();
        }

        public static float ScaleBroom(float speed, Rigidbody2D rider) => ScalePlayerSpeed(speed, rider);

        public static float ScaleManualInput(float speed, Rigidbody2D player) => ScalePlayerSpeed(speed, player);

        public static float Scale(float speed, MonoBehaviour mover, bool scriptedDirection) =>
            scriptedDirection ? speed : ScalePlayerSpeed(speed, mover);

        private static float ScalePlayerSpeed(float speed, Component actor)
        {
            if (!actor || Selection == 0) return speed;
            for (Transform owner = actor.transform; owner != null; owner = owner.parent)
                if (owner.CompareTag("Player")) return speed * Multipliers[Selection];
            return speed;
        }
    }
}
