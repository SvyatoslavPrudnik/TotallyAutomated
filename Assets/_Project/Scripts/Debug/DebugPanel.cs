using UnityEngine;
using UnityEngine.InputSystem;

namespace TotallyAutomated.DebugTools
{
    // Debug overlay: build info and FPS. Toggled with a key (F1 by default).
    public class DebugPanel : MonoBehaviour
    {
        [SerializeField] private bool visibleOnStart = true;
        [SerializeField] private Key toggleKey = Key.F1;
        [SerializeField] private Vector2 position = new Vector2(10f, 10f);
        [SerializeField] private float width = 320f;

        private bool visible;
        private float smoothedFps;

        private void Awake()
        {
            visible = visibleOnStart;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[toggleKey].wasPressedThisFrame)
            {
                visible = !visible;
            }

            if (Time.unscaledDeltaTime > 0f)
            {
                float fps = 1f / Time.unscaledDeltaTime;
                smoothedFps = smoothedFps <= 0f ? fps : Mathf.Lerp(smoothedFps, fps, 0.1f);
            }
        }

        private void OnGUI()
        {
            if (!visible)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(position.x, position.y, width, 200f), GUI.skin.box);
            GUILayout.Label($"{Application.productName} {Application.version}");
            GUILayout.Label($"Unity {Application.unityVersion}");
            GUILayout.Label($"FPS: {smoothedFps:F0}");
            GUILayout.Label($"{toggleKey}: hide panel");
            GUILayout.EndArea();
        }
    }
}
