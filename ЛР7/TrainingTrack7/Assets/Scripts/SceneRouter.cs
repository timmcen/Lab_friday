using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrainingTrack7
{
    public sealed class SceneRouter : MonoBehaviour
    {
        public bool Busy { get; private set; }
        public float Progress { get; private set; }
        public string Status { get; private set; } = "";

        public bool Request(string sceneName)
        {
            if (Busy) return false;
            if (sceneName != "Menu" && sceneName != "Track01" && sceneName != "Track02")
            { Status = "Неизвестный уровень."; return false; }
            if (sceneName == "Track02" && new ProgressStore().Unlocked < 2)
            { Status = "Сначала завершите первый уровень."; return false; }
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            { Status = "Добавьте сцену " + sceneName + " в Scene List."; return false; }
            Busy = true;
            Progress = 0f;
            Status = "Загрузка...";
            StartCoroutine(LoadRoutine(sceneName));
            return true;
        }

        private AsyncOperation BeginLoad(string sceneName)
        {
            try { return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single); }
            catch (Exception ex) { Status = "Ошибка загрузки: " + ex.Message; return null; }
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            AsyncOperation operation = BeginLoad(sceneName);
            if (operation == null)
            {
                Busy = false;
                yield break;
            }
            while (!operation.isDone)
            {
                Progress = Mathf.Clamp01(operation.progress / 0.9f);
                yield return null;
            }
            Progress = 1f;
            Busy = false;
        }
    }
}
