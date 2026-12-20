using UnityEngine;
using UnityEngine.InputSystem;
namespace TrainingTrack8
{
    public sealed class PauseDemo : MonoBehaviour
    {
        private bool paused;
        private void Update()
        {
            Keyboard keys=Keyboard.current;
            if(keys!=null && keys.spaceKey.wasPressedThisFrame)
            { paused=!paused; Time.timeScale=paused?0f:1f; }
            transform.Rotate(Vector3.up,30f*Time.deltaTime);
        }
        private void OnGUI() { GUILayout.Label(paused?"Пауза. Пробел: продолжить":"Вращение. Пробел: пауза"); }
        private void OnDisable() { Time.timeScale=1f; }
    }
}
