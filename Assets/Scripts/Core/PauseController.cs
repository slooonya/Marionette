using UnityEngine;

public class PauseController : MonoBehaviour {

    public static bool IsGamePaused { get; private set; } = false;

    public static void SetPause(bool pause) {
        if (IsGamePaused == pause) return;

        IsGamePaused = pause;
        Time.timeScale = pause ? 0f : 1f;

        if (pause)
            AudioManager.Instance.PauseMusic();
        else
            AudioManager.Instance.ResumeMusic();
    }
}
