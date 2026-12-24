using System.IO;
using Newtonsoft.Json;

namespace BlossomTales2.Randomizer.mm
{
    public static class RandomizerSettings
    {
        public static uint? SeedNumber = null;
        public static bool? UnlockAll = null;
        public static GamePlaySettings GamePlay = new GamePlaySettings();

        public class GamePlaySettings
        {
            public bool RandomizeColiseumCoins = false;
            public LocationPool LocationPools = LocationPool.None;
            public bool? Mount = null;
            public bool? Instrument = null;
            public bool? RandomizeCombatSkill = null;
        }

        public static void Load(string path)
        {
            if (!File.Exists(path))
            {
                InitializeDefaultSettings();
                return;
            }

            string json = File.ReadAllText(path);

            var loaded = JsonConvert.DeserializeObject<RandomizerSettingsFile>(json);

            if (loaded != null)
            {
                SeedNumber = loaded.SeedNumber;
                UnlockAll = loaded.UnlockAll;

                if (loaded.GamePlay != null)
                {
                    GamePlay = loaded.GamePlay;
                }
            }
        }

        private static void InitializeDefaultSettings()
        {
            SeedNumber = null;
            UnlockAll = null;
            GamePlay = new GamePlaySettings { LocationPools = LocationPool.AllExceptKeyPieces };
        }

        private class RandomizerSettingsFile
        {
            public uint? SeedNumber { get; set; }
            public bool? UnlockAll { get; set; }

            public bool? RandomizeCombatSkill { get; set; }

            public GamePlaySettings GamePlay { get; set; }
        }
    }
}
