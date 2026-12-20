using System;
using UnityEngine;

namespace TrainingTrack
{
    // Геометрия учебной площадки. Все расстояния заданы в единицах Unity.
    public static class TrackLayout
    {
        public const int MaxCount = 8; // Восемь позиций: от z = -14 до z = 14.
        public const float Height = 0.75f; // Половина высоты препятствия 1.5.

        public static void Validate(int count, float sideOffset, float firstZ, float spacing)
        {
            if (count < 1 || count > MaxCount)
                throw new ArgumentException("Количество должно быть от 1 до 8.");
            if (!IsFinite(sideOffset) || sideOffset < 1f || sideOffset > 4f)
                throw new ArgumentException("Боковое смещение должно быть от 1 до 4.");
            if (!IsFinite(firstZ) || !IsFinite(spacing) || spacing < 2f)
                throw new ArgumentException("Начальная позиция должна быть числом, шаг не меньше 2.");
            float lastZ = firstZ + (count - 1) * spacing;
            if (firstZ < -18f || lastZ > 18f)
                throw new ArgumentException("Препятствия должны оставаться между z = -18 и z = 18.");
        }

        public static Vector3 Position(int index, float sideOffset, float firstZ, float spacing)
        {
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            // Чётные индексы размещаются слева (-sideOffset), нечётные — справа (+sideOffset).
            float x = (index % 2 == 0) ? -sideOffset : sideOffset;
            float z = firstZ + index * spacing;
            return new Vector3(x, Height, z);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
