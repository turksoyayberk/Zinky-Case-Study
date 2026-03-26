using UnityEngine;

namespace Utilities
{
    public static class PlayerPrefsManager
    {
        private const string Level = "level";

        public static void SetLevel(int value) => PlayerPrefs.SetInt(Level, value);
        public static int GetLevel() => PlayerPrefs.GetInt(Level, 0);
    }
}