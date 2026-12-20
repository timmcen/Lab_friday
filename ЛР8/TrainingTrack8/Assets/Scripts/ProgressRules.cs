using System;

namespace TrainingTrack8
{
    public static class ProgressRules
    {
        public const int LevelCount = 2;

        public static void CheckLevel(int level)
        {
            if (level < 1 || level > LevelCount)
                throw new ArgumentOutOfRangeException(nameof(level));
        }

        public static float BetterTime(float previous, float result)
        {
            if (float.IsNaN(result) || float.IsInfinity(result) || result <= 0)
                throw new ArgumentOutOfRangeException(nameof(result));
            if (float.IsNaN(previous) || float.IsInfinity(previous) || previous <= 0)
                return result;
            return Math.Min(previous, result);
        }

        public static int AfterCompletion(int unlocked, int completed)
        {
            CheckLevel(completed);
            if (unlocked < 1 || unlocked > LevelCount)
                throw new ArgumentOutOfRangeException(nameof(unlocked));
            if (completed > unlocked)
                throw new InvalidOperationException("Сначала завершите предыдущий уровень.");
            return Math.Max(unlocked, Math.Min(completed + 1, LevelCount));
        }
    }
}
