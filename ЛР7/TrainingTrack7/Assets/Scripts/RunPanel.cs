using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace TrainingTrack7
{
    // Панель предоставлена готовой. Самостоятельный Canvas относится к ЛР 8.
    public sealed class RunPanel : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        [SerializeField] private SceneRouter router;
        private string counters = "Предметы: 0 / 3. Контакты: 0";
        private GUIStyle label;
        private bool resetting;
        private readonly ProgressStore store = new ProgressStore();

        private void OnEnable() { if (level != null) level.Changed += Refresh; }
        private void Start() { Refresh(); }
        private void OnDisable() { if (level != null) level.Changed -= Refresh; }
        private void Refresh()
        {
            if (level == null || level.State == null) return;
            counters = "Предметы: " + level.State.Collected + " / " + level.State.Required
                + ". Контакты: " + level.State.Hits;
        }
        private void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null || router == null || router.Busy || level == null) return;
            if (keys.rKey.wasPressedThisFrame) Restart();
            if (keys.escapeKey.wasPressedThisFrame) Go("Menu");
        }
        private void Go(string name)
        {
            if (router != null && router.Request(name) && level != null && level.Pilot != null)
                level.Pilot.StopMotion();
        }
        private void Restart() { Go(SceneManager.GetActiveScene().name); }
        private string BestText(int id)
        {
            float best = store.Best(id);
            return best > 0 ? best.ToString("F2") + " с" : "нет результата";
        }
        private void OnGUI()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            }
            // Размеры относятся только к готовой панели.
            float width = Mathf.Min(540f, Screen.width - 24f);
            GUILayout.BeginArea(new Rect(12, 12, width, level == null ? 360f : 285f), GUI.skin.box);
            bool oldEnabled = GUI.enabled;
            bool busy = router != null && router.Busy;
            GUI.enabled = oldEnabled && !busy;
            if (level == null)
            {
                GUILayout.Label("Учебная трасса: два уровня", label);
                GUILayout.Label("Соберите три предмета и доберитесь до финиша. Управление WASD или стрелками.", label);
                GUILayout.Label("Рекорд уровня 1: " + BestText(1), label);
                GUILayout.Label("Рекорд уровня 2: " + BestText(2), label);
                if (GUILayout.Button("Начать уровень 1", GUILayout.Height(32))) Go("Track01");
                GUI.enabled = oldEnabled && !busy && store.Unlocked >= 2;
                if (GUILayout.Button("Начать уровень 2", GUILayout.Height(32))) Go("Track02");
                GUI.enabled = oldEnabled && !busy;
                if (!resetting && GUILayout.Button("Сбросить учебный прогресс")) resetting = true;
                if (resetting)
                {
                    GUILayout.Label("Удалить оба рекорда и закрыть второй уровень?", label);
                    if (GUILayout.Button("Да, сбросить")) { store.Reset(); resetting = false; }
                    if (GUILayout.Button("Нет")) resetting = false;
                }
            }
            else
            {
                GUILayout.Label("Уровень " + level.LevelNumber + ". WASD / стрелки. R: заново. Esc: меню.", label);
                GUILayout.Label(counters, label);
                if (level.State != null) GUILayout.Label("Время: " + level.State.Seconds.ToString("F2") + " с", label);
                if (level.Pilot != null) GUILayout.Label("Скорость по земле: " + level.Pilot.HorizontalSpeed.ToString("F2") + " м/с", label);
                GUILayout.Label(level.Status, label);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Начать заново")) Restart();
                if (GUILayout.Button("В меню")) Go("Menu");
                GUILayout.EndHorizontal();
                if (level.State != null && level.State.Finished && level.LevelNumber == 1 && store.Unlocked >= 2)
                    if (GUILayout.Button("Перейти на уровень 2")) Go("Track02");
            }
            GUI.enabled = oldEnabled;
            if (router != null && router.Status.Length > 0) GUILayout.Label(router.Status, label);
            if (busy) GUILayout.HorizontalSlider(router.Progress, 0f, 1f);
            GUILayout.EndArea();
        }
    }
}
