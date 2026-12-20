using System;
using UnityEngine;

namespace TrainingTrack7
{
    public sealed class LevelController : MonoBehaviour
    {
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private PilotMotor pilot;
        [SerializeField] private SceneRouter router;
        private readonly ProgressStore progress = new ProgressStore();
        public RunState State { get; private set; }
        public PilotMotor Pilot { get { return pilot; } }
        public int LevelNumber { get { return levelNumber; } }
        public string Status { get; private set; } = "Соберите три предмета и войдите в зелёную зону.";
        public event Action Changed;
        public bool CanMove { get { return isActiveAndEnabled && State != null && !State.Finished && router != null && !router.Busy; } }

        private void Awake()
        {
            State = new RunState(3); // На каждом уровне находятся три предмета с Id 1, 2, 3.
        }
        private void OnEnable() { if (pilot != null) pilot.BarrierHit += OnBarrierHit; }
        private void OnDisable() { if (pilot != null) pilot.BarrierHit -= OnBarrierHit; }
        private void Start()
        {
            if (pilot == null || router == null) Status = "Назначьте Pilot и Router в Inspector.";
            if (levelNumber > progress.Unlocked)
            {
                Status = "Уровень ещё закрыт. Начните с меню.";
                enabled = false;
                if (pilot != null) pilot.enabled = false;
            }
            Changed?.Invoke();
        }
        private void Update()
        {
            if (CanMove) State.Tick(Time.deltaTime);
        }
        public bool TryCollect(int id)
        {
            if (!CanMove || !State.Collect(id)) return false;
            Status = "Предмет собран: " + State.Collected + " из " + State.Required;
            Changed?.Invoke();
            return true;
        }
        private void OnBarrierHit()
        {
            if (!CanMove) return;
            State.AddHit();
            Status = "Контакт с препятствием. Событий: " + State.Hits;
            Changed?.Invoke();
        }
        public bool TryFinish()
        {
            if (!CanMove) return false;
            if (State.Collected != State.Required)
            {
                Status = "Сначала соберите все три предмета.";
                Changed?.Invoke();
                return false;
            }
            if (!State.Finish()) return false;
            if (pilot != null) pilot.StopMotion();
            try
            {
                progress.RecordCompletion(levelNumber, (float)State.Seconds);
                Status = "Уровень завершён за " + State.Seconds.ToString("F2") + " с. Результат сохранён.";
            }
            catch (Exception ex)
            {
                Status = "Уровень завершён, но запись не выполнена: " + ex.Message;
                Debug.LogWarning(Status);
            }
            Changed?.Invoke();
            return true;
        }
    }
}
