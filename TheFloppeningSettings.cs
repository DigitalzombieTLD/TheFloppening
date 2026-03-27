using System.IO;
using System.Reflection;
using UnityEngine;
using ModSettings;
using Il2CppNodeCanvas.Tasks.Conditions;

namespace TheFloppening
{
    internal class TheFloppeningSettings : JsonModSettings
    {
        [Section("Flaregun Launcher")]

        [Name("Explosive yield")]
        [Description("Because overkill is underrated")]
        [Slider(0, 1200)]
        public int flareExplosiveYield = 2;

        [Name("Explosion Raidus")]
        [Description("Because overkill is underrated")]
        [Slider(0, 100)]
        public float flareExplosiveRadius = 10;

        [Section("Item Spawner")]


        [Name("Item")]
        [Description("Choose between stick, stones or sticks & stones")]
        [Choice("Sticks", "Stones", "Cans", "Coal", "Random")]
        public int itemSpawn = 2;


        [Name("Amount")]
        [Description("Because overkill is underrated")]
        [Slider(1, 300)]
        public int showerAmount = 10;

        [Name("Speed")]
        [Description("Because overkill is underrated")]
        [Slider(1, 60)]
        public int showerSpeed = 2;

        [Name("Key")]
        [Description("Key")]
        public KeyCode showerButton = KeyCode.LeftAlt;


     
		



		protected override void OnConfirm()
        {
            base.OnConfirm();
            Settings.explosiveScale = new Vector3(flareExplosiveRadius, flareExplosiveRadius, flareExplosiveRadius);
        }
    }

    internal static class Settings
    {
        public static TheFloppeningSettings options;
        public static Vector3 explosiveScale;

        public static void OnLoad()
        {
            options = new TheFloppeningSettings();
            options.AddToModSettings("TheFloppening");
            Settings.explosiveScale = new Vector3(Settings.options.flareExplosiveRadius, Settings.options.flareExplosiveRadius, Settings.options.flareExplosiveRadius);
        }
    }
}
