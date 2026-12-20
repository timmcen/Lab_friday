using System;
using UnityEditor;
using UnityEngine;

namespace TrainingTrack7.EditorTools
{
    public static class LabChecks
    {
        private static int total;
        private static int passed;
        private static void Check(bool result, string name)
        {
            total++;
            if (result) { passed++; Debug.Log("ПРОЙДЕНО: " + name); }
            else Debug.LogError("НЕ ПРОЙДЕНО: " + name);
        }
        private static void Reject(Action action, string name)
        {
            bool rejected = false;
            try { action(); } catch (ArgumentException) { rejected = true; }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected, name);
        }
        [MenuItem("Практикум/ЛР 7/Проверить правила и сохранение")]
        public static void Rules()
        {
            total = passed = 0;
            RunState s = new RunState(3);
            Check(s.Collected == 0 && !s.Finished, "Новая попытка пуста");
            Check(s.Required == 3, "Нужны три предмета");
            Check(s.Collect(1), "Первый предмет");
            Check(!s.Collect(1), "Повторный Id не засчитан");
            Check(!s.Collect(0), "Нулевой Id отклонён");
            Check(!s.Collect(4), "Лишний Id отклонён");
            Check(s.Collected == 1, "Ошибки не меняют счётчик");
            s.AddHit(); s.AddHit();
            Check(s.Hits == 2, "Два события контакта");
            s.Tick(0.5); s.Tick(0.5);
            Check(Math.Abs(s.Seconds - 1.0) < 0.000001, "Время суммируется");
            Check(!s.Finish(), "Ранний финиш отклонён");
            Check(s.Collect(2), "Второй предмет");
            Check(s.Collect(3), "Третий предмет");
            Check(s.Finish(), "Первый успешный финиш");
            Check(s.Finished, "Состояние завершено");
            Check(!s.Finish(), "Повторный финиш отклонён");
            Check(!s.Collect(1), "После финиша сбор закрыт");
            s.Tick(2);
            Check(Math.Abs(s.Seconds - 1.0) < 0.000001, "После финиша время не растёт");
            s.AddHit(); Check(s.Hits == 2, "После финиша счётчик контактов не растёт");
            RunState zero = new RunState(1); zero.Collect(1);
            Check(!zero.Finish(), "Нулевое время не становится рекордом");
            Reject(() => new RunState(0), "Недопустимая цель сбора");
            Reject(() => s.Tick(-1), "Отрицательное время");
            Reject(() => s.Tick(double.NaN), "NaN вместо времени");
            Reject(() => s.Tick(double.PositiveInfinity), "Бесконечное время");
            Check(ProgressRules.BetterTime(12, 9) == 9, "Улучшение рекорда");
            Check(ProgressRules.BetterTime(9, 12) == 9, "Медленный результат не ухудшает рекорд");
            Check(ProgressRules.BetterTime(0, 10) == 10, "Первый рекорд");
            Reject(() => ProgressRules.BetterTime(10, 0), "Нулевой результат отклонён");
            Check(ProgressRules.AfterCompletion(1, 1) == 2, "Открытие второго уровня");
            Check(ProgressRules.AfterCompletion(2, 2) == 2, "Несуществующий третий уровень не открывается");
            Reject(() => ProgressRules.AfterCompletion(1, 2), "Закрытый второй уровень не завершается");
            ProgressStore store = new ProgressStore("SSRIP7.Checks.");
            try
            {
                store.Reset(); store.RecordCompletion(1, 10);
                Check(store.Unlocked == 2 && store.Best(1) == 10, "Запись прогресса в отдельные ключи");
                store.RecordCompletion(1, 12);
                Check(store.Best(1) == 10, "Медленная попытка сохраняет прежний рекорд");
                store.RecordCompletion(1, 8);
                Check(store.Best(1) == 8, "Быстрая попытка обновляет рекорд");
                store.Reset();
                Check(store.Unlocked == 1 && store.Best(1) == 0 && store.Best(2) == 0, "Локальный сброс");
            }
            finally { store.Reset(); }
            Debug.Log("Правила и сохранение: " + passed + " из " + total);
            EditorUtility.DisplayDialog("ЛР 7", "Правила и сохранение: " + passed + " из " + total
                + ". Физика и переходы проверяются отдельно в Play.", "Понятно");
        }

        [MenuItem("Практикум/ЛР 7/Проверить открытую сцену")]
        public static void Scene()
        {
            total = passed = 0;
            PilotMotor[] pilots = UnityEngine.Object.FindObjectsByType<PilotMotor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Pickup[] items = UnityEngine.Object.FindObjectsByType<Pickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Check(pilots.Length == 1, "Один управляемый объект");
            Check(items.Length == 3, "Три предмета");
            bool ids = true;
            for (int id = 1; id <= 3; id++)
            {
                int count = 0; foreach (Pickup item in items) if (item.Id == id) count++;
                if (count != 1) ids = false;
            }
            Check(ids, "Id предметов 1, 2, 3 без повторов");
            Check(UnityEngine.Object.FindObjectsByType<Barrier>(FindObjectsSortMode.None).Length == 8, "Восемь отмеченных препятствий");
            Check(UnityEngine.Object.FindObjectsByType<FinishZone>(FindObjectsSortMode.None).Length == 1, "Одна зона финиша");
            if (pilots.Length == 1)
            {
                Rigidbody body = pilots[0].GetComponent<Rigidbody>();
                Check(body != null && !body.isKinematic && body.useGravity, "Динамическое тело с гравитацией");
                Check(body != null && (body.constraints & RigidbodyConstraints.FreezeRotation) == RigidbodyConstraints.FreezeRotation, "Вращение заблокировано");
                Check(body != null && (body.constraints & RigidbodyConstraints.FreezePosition) == 0, "Положение не заблокировано");
                Collider c = pilots[0].GetComponent<Collider>();
                Check(c != null && !c.isTrigger, "Коллайдер игрока не триггер");
            }
            bool triggers = true;
            foreach (Pickup item in items)
            { Collider c = item.GetComponent<Collider>(); if (c == null || !c.isTrigger) triggers = false; }
            Check(triggers, "Коллайдеры предметов являются триггерами");
            foreach (string name in new[] { "Menu", "Track01", "Track02" })
                Check(Application.CanStreamedLevelBeLoaded(name), "Сцена доступна для загрузки: " + name);
            Debug.Log("Устройство сцены: " + passed + " из " + total);
            EditorUtility.DisplayDialog("ЛР 7", "Устройство сцены: " + passed + " из " + total
                + ". Ожидаются 13 проверок для Track01 и Track02.", "Понятно");
        }
    }
}
