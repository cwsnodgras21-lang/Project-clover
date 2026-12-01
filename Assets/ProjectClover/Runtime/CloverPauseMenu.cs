using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ProjectClover
{
    public sealed class CloverPauseMenu : MonoBehaviour
    {
        public bool IsPaused { get; private set; }
        bool confirmNewGame;

        void Update()
        {
            if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)) SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused; confirmNewGame = false; Time.timeScale = paused ? 0 : 1;
        }

        void OnDisable() { if (IsPaused) Time.timeScale = 1; }
        void OnGUI()
        {
            var scale = Mathf.Max(1f, Screen.height / 900f);
            var safe = Screen.safeArea;
            if (!IsPaused)
            {
                var button = new Rect(safe.xMax - 72 * scale, Screen.height - safe.yMax + 16 * scale, 56 * scale, 50 * scale);
                if (GUI.Button(button, "Ⅱ")) SetPaused(true);
                return;
            }
            CloverStorybookUI.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.2f, .16f, .12f, .45f));
            var area = new Rect(Screen.width / 2f - 190 * scale, Screen.height / 2f - 180 * scale, 380 * scale, 360 * scale);
            CloverStorybookUI.Panel(area);
            GUILayout.BeginArea(area);
            var title = CloverStorybookUI.Text(28, TextAnchor.MiddleCenter);
            GUILayout.Label("Project Clover", title, GUILayout.Height(65 * scale));
            GUILayout.Label("Sound", CloverStorybookUI.Text(16, TextAnchor.MiddleLeft, FontStyle.Normal), GUILayout.Height(28 * scale));
            AudioListener.volume = GUILayout.HorizontalSlider(AudioListener.volume, 0, 1, GUILayout.Height(32 * scale));
            if (GUILayout.Button("Resume", GUILayout.Height(58 * scale))) SetPaused(false);
            if (!confirmNewGame)
            {
                if (GUILayout.Button("New Game", GUILayout.Height(52 * scale))) confirmNewGame = true;
            }
            else
            {
                GUILayout.Label("Erase village progress?", CloverStorybookUI.Text(18, TextAnchor.MiddleCenter), GUILayout.Height(45 * scale));
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Cancel", GUILayout.Height(48 * scale))) confirmNewGame = false;
                if (GUILayout.Button("Erase & Restart", GUILayout.Height(48 * scale)))
                {
                    CloverSaveSystem.DeleteSave(); Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }
    }
}
