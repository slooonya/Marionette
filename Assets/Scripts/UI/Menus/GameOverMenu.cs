using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour {
    [SerializeField] private GameObject menuCanvas;

    private void Awake() {
        menuCanvas.SetActive(false);
    }

    public void Show() {
        gameObject.SetActive(true);
        menuCanvas.SetActive(true);
        PauseController.SetPause(true);
        AudioManager.Instance.PlaySFX(SFX.GameOver);
    }

    public void Hide() {
        menuCanvas.SetActive(false);
    }

    public void Restart() {
        AudioManager.Instance.PlaySFX(SFX.Click);
        PauseController.SetPause(false);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit() {
        AudioManager.Instance.PlaySFX(SFX.Click);
        PauseController.SetPause(false);

        SceneManager.LoadScene("Main Menu");
    }
}
