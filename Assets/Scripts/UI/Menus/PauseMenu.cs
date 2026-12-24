using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour {

    [SerializeField] private GameObject menuCanvas;

    private void Start() {
        menuCanvas.SetActive(false);
        PauseController.SetPause(false);
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            Toggle();
        }
    }

    private void Toggle() {
        if (LevelManager.CurrentState != GameState.Playing && !PauseController.IsGamePaused)
            return;

        bool newPauseState = !PauseController.IsGamePaused;

        PauseController.SetPause(newPauseState);
        menuCanvas.SetActive(newPauseState);

        AudioManager.Instance.PlaySFX(SFX.Click);
    }

    public void Resume() {
        menuCanvas.SetActive(false);
        PauseController.SetPause(false);
        AudioManager.Instance.PlaySFX(SFX.Click);
    }

    public void Restart() {
        PauseController.SetPause(false);
        AudioManager.Instance.PlaySFX(SFX.Click);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit() {
        PauseController.SetPause(false);
        AudioManager.Instance.PlaySFX(SFX.Click);

        SceneManager.LoadScene("Main Menu");
    }

}
