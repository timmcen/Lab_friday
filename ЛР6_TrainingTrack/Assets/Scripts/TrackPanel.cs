using UnityEngine;
using UnityEngine.InputSystem;

namespace TrainingTrack
{
    // Готовая панель для проверки. Разработка Canvas будет в одной из следующих работ.
    public sealed class TrackPanel : MonoBehaviour
    {
        [SerializeField] private ObstacleSpawner spawner;
        [SerializeField] private OrbitCamera orbitCamera;
        private GUIStyle textStyle;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.gKey.wasPressedThisFrame && spawner != null) spawner.Generate();
            if (keyboard.cKey.wasPressedThisFrame && spawner != null) spawner.Clear();
            if (keyboard.rKey.wasPressedThisFrame && orbitCamera != null) orbitCamera.ResetView();
        }

        private void OnGUI()
        {
            if (textStyle == null)
            {
                textStyle = new GUIStyle(GUI.skin.label);
                textStyle.fontSize = 16; // Размер текста панели, не параметр алгоритма.
                textStyle.wordWrap = true;
            }
            GUILayout.BeginArea(new Rect(12, 12, 430, 205), GUI.skin.box);
            GUILayout.Label("Учебная трасса", textStyle);
            GUILayout.Label("A / D или стрелки: поворот. R: исходный вид.", textStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Создать (G)") && spawner != null) spawner.Generate();
            if (GUILayout.Button("Очистить (C)") && spawner != null) spawner.Clear();
            if (GUILayout.Button("Камера (R)") && orbitCamera != null) orbitCamera.ResetView();
            GUILayout.EndHorizontal();
            string message = spawner == null ? "Назначьте Spawner" : spawner.Status;
            GUILayout.Label(message, textStyle);
            GUILayout.Label("Рабочих препятствий: " + (spawner == null ? 0 : spawner.SpawnedCount), textStyle);
            GUILayout.EndArea();
        }
    }
}
