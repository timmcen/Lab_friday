using System;
using UnityEditor;
using UnityEngine;
using TrainingTrack;

public static class LabChecks
{
    private static int passed;
    private static int failed;

    [MenuItem("Практикум/Проверить расчёт позиций")]
    public static void CheckLayout()
    {
        passed = 0; failed = 0;
        Test("Первая позиция", () => Equal(TrackLayout.Position(0, 2f, -14f, 4f), new Vector3(-2f, 0.75f, -14f)));
        Test("Вторая позиция", () => Equal(TrackLayout.Position(1, 2f, -14f, 4f), new Vector3(2f, 0.75f, -10f)));
        Test("Последняя позиция", () => Equal(TrackLayout.Position(7, 2f, -14f, 4f), new Vector3(2f, 0.75f, 14f)));
        Test("Другая ширина", () => Equal(TrackLayout.Position(2, 3f, -14f, 4f), new Vector3(-3f, 0.75f, -6f)));
        Test("Другой шаг", () => Equal(TrackLayout.Position(2, 2f, -10f, 3f), new Vector3(-2f, 0.75f, -4f)));
        Test("Отрицательный индекс", () => Reject(() => TrackLayout.Position(-1, 2f, -14f, 4f)));
        Test("Основные настройки", () => TrackLayout.Validate(8, 2f, -14f, 4f));
        Test("Одно препятствие", () => TrackLayout.Validate(1, 2f, -14f, 4f));
        Test("Нулевое количество", () => Reject(() => TrackLayout.Validate(0, 2f, -14f, 4f)));
        Test("Девять препятствий", () => Reject(() => TrackLayout.Validate(9, 2f, -14f, 4f)));
        Test("Слишком малый шаг", () => Reject(() => TrackLayout.Validate(8, 2f, -14f, 0f)));
        Test("Выход за конец площадки", () => Reject(() => TrackLayout.Validate(8, 2f, -14f, 5f)));
        Test("Выход за начало площадки", () => Reject(() => TrackLayout.Validate(8, 2f, -19f, 4f)));
        Test("Слишком широкая расстановка", () => Reject(() => TrackLayout.Validate(8, 5f, -14f, 4f)));
        Test("Недопустимое число", () => Reject(() => TrackLayout.Validate(8, float.NaN, -14f, 4f)));
        Finish("Расчёт позиций");
    }

    [MenuItem("Практикум/Проверить сцену в Play Mode")]
    public static void CheckScene()
    {
        if (!Application.isPlaying) { EditorUtility.DisplayDialog("Проверка", "Сначала откройте TrainingTrack и включите Play.", "ОК"); return; }
        passed = 0; failed = 0;
        var spawner = UnityEngine.Object.FindFirstObjectByType<ObstacleSpawner>();
        var orbit = UnityEngine.Object.FindFirstObjectByType<OrbitCamera>();
        Test("Генератор назначен", () => Require(spawner != null));
        Test("Камера назначена", () => Require(orbit != null));
        if (spawner == null || orbit == null) { Finish("Сцена"); return; }
        Test("Ссылка на префаб", () => Require(spawner.ObstaclePrefab != null));
        Test("Контейнер созданных объектов", () => Require(spawner.GeneratedRoot != null));
        Test("Цель камеры", () => Require(orbit.Target != null));
        Test("Очистка", () => { spawner.Clear(); Require(spawner.SpawnedCount == 0); });
        Test("Создание", () => { spawner.Generate(); Require(spawner.SpawnedCount == 8); });
        Test("Повторное создание", () => { spawner.Generate(); Require(spawner.SpawnedCount == 8); });
        Test("Число активных потомков", () => { int count = 0; foreach (Transform t in spawner.GeneratedRoot) if (t.gameObject.activeSelf) count++; Require(count == 8); });
        Test("Сброс камеры", () => { orbit.Step(1f, 1f); orbit.ResetView(); Require(Mathf.Abs(orbit.Yaw) < 0.001f); });
        Test("Разные интервалы кадра", () => { orbit.ResetView(); for (int i = 0; i < 60; i++) orbit.Step(1f, 1f / 60f); float a = orbit.Yaw; orbit.ResetView(); for (int i = 0; i < 30; i++) orbit.Step(1f, 1f / 30f); Require(Mathf.Abs(a - orbit.Yaw) < 0.001f); orbit.ResetView(); });
        Finish("Сцена");
    }

    private static void Test(string name, Action action)
    {
        try { action(); passed++; Debug.Log("Успех: " + name); }
        catch (Exception error) { failed++; Debug.LogError(name + ": " + error.Message); }
    }
    private static void Require(bool condition) { if (!condition) throw new InvalidOperationException("Условие проверки не выполнено"); }
    private static void Equal(Vector3 actual, Vector3 expected) { Require((actual - expected).sqrMagnitude < 0.000001f); }
    private static void Reject(Action action)
    {
        try { action(); } catch (ArgumentException) { return; }
        throw new InvalidOperationException("Ожидался отказ неверным параметрам");
    }
    private static void Finish(string name)
    {
        EditorUtility.DisplayDialog(name, "Успешно: " + passed + ". Ошибок: " + failed + ". Подробности в Console.", "ОК");
    }
}
