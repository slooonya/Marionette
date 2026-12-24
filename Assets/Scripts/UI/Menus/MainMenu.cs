using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string firstLevelName = "Epilogue";

    private void Start() {
        HideAll();
    }

    public void StartNewGame() {
        AudioManager.Instance.PlaySFX(SFX.Click);
        SceneManager.LoadScene(firstLevelName);
    }

    public void ShowSettings() {
        settingsPanel.SetActive(true);
        AudioManager.Instance.PlaySFX(SFX.Click);
    }

    public void ExitGame() {
        AudioManager.Instance.PlaySFX(SFX.Click);
        Application.Quit();
    }

    private void HideAll() {
        settingsPanel.SetActive(false);
    }
}
