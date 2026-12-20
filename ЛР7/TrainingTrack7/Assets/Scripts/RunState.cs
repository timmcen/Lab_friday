using System;
using System.Collections.Generic;

namespace TrainingTrack7
{
    // Состояние одной попытки. Не содержит ссылок на сцену.
    public sealed class RunState
    {
        private readonly List<int> collected = new List<int>();
        public int Required { get; private set; }
        public int Collected { get { return collected.Count; } }
        public int Hits { get; private set; }
        public double Seconds { get; private set; }
        public bool Finished { get; private set; }

        public RunState(int required)
        {
            if (required < 1) throw new ArgumentOutOfRangeException(nameof(required));
            Required = required;
        }

        public bool Collect(int id)
        {
            if (Finished || id < 1 || id > Required || collected.Contains(id)) return false;
            collected.Add(id);
            return true;
        }

        public void Tick(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!Finished) Seconds += seconds;
        }

        public void AddHit() { if (!Finished) Hits++; }

        public bool Finish()
        {
            if (Finished || Collected != Required || Seconds <= 0) return false;
            Finished = true;
            return true;
        }
    }
}
