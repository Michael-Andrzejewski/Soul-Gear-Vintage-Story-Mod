using Vintagestory.API.Common;

namespace SoulGear
{
    public class SoulGearConfig
    {
        // true: the Soul Gear recipe needs a temporal gear in the middle, with the four rusty gears around it.
        // false (default): the original recipe, four rusty gears around an empty middle.
        public bool UseTemporalGearRecipe = false;

        private static SoulGearConfig loaded;

        public static SoulGearConfig Current => loaded ?? new SoulGearConfig();

        public static void Load(ICoreAPI api)
        {
            try
            {
                loaded = api.LoadModConfig<SoulGearConfig>("soulgear.json");
                if (loaded == null) loaded = new SoulGearConfig();
            }
            catch
            {
                loaded = new SoulGearConfig();
                api.Logger.Warning("[SoulGear] Failed to load config, using defaults.");
            }

            api.StoreModConfig(loaded, "soulgear.json");
        }
    }
}
