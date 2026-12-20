using System;
using UnityEngine;

namespace TrainingTrack7
{
    public sealed class ProgressStore
    {
        private readonly string prefix;
        public ProgressStore(string prefix = "SSRIP7.Progress.")
        {
            if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("Нужен префикс ключей.");
            this.prefix = prefix;
        }
        public int Unlocked { get { return Mathf.Clamp(PlayerPrefs.GetInt(prefix + "Unlocked", 1), 1, ProgressRules.LevelCount); } }

        public float Best(int level)
        {
            ProgressRules.CheckLevel(level);
            float value = PlayerPrefs.GetFloat(prefix + "Best." + level, 0f);
            return float.IsNaN(value) || float.IsInfinity(value) || value < 0 ? 0f : value;
        }

        public void RecordCompletion(int level, float seconds)
        {
            ProgressRules.CheckLevel(level);
            float best = ProgressRules.BetterTime(Best(level), seconds);
            int unlocked = ProgressRules.AfterCompletion(Unlocked, level);
            PlayerPrefs.SetFloat(prefix + "Best." + level, best);
            PlayerPrefs.SetInt(prefix + "Unlocked", unlocked);
            PlayerPrefs.Save();
        }

        public void Reset()
        {
            PlayerPrefs.DeleteKey(prefix + "Unlocked");
            for (int level = 1; level <= ProgressRules.LevelCount; level++)
                PlayerPrefs.DeleteKey(prefix + "Best." + level);
            PlayerPrefs.Save();
        }
    }
}
