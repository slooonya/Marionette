using System.Collections;
using TMPro;
using UnityEngine;

public class TextController : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI screenText;
    [SerializeField] private TextMeshProUGUI finalText;

    public IEnumerator TypeLine(string line, int step) {
        screenText.text = "";

        float baseDelay = Mathf.Lerp(0.03f, 0.06f, step / 5f);

        for (int i = 0; i < line.Length; i++) {
            screenText.text += line[i];

            float delay = baseDelay + Random.Range(0f, 0.03f);

            if (Random.value < Mathf.Lerp(0.02f, 0.1f, step / 5f)) {
                screenText.text += "_";
                yield return new WaitForSeconds(0.05f);
                screenText.text = screenText.text.Remove(screenText.text.Length - 1);
            }

            StartCoroutine(FlickerText(0.5f));

            yield return new WaitForSeconds(delay);
        }
    }

    public IEnumerator TypeFinalLine(string line) {
        finalText.text = "";

        float delay = 0.05f;

        for (int i = 0; i < line.Length; i++) {
            finalText.text += line[i];

            if (Random.value < 0.08f) {
                finalText.text += "_";
                yield return new WaitForSeconds(0.06f);
                finalText.text = finalText.text.Remove(finalText.text.Length - 1);
            }

            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator FlickerText(float duration) {
        float time = 0;

        while (time < duration) {
            time += Time.deltaTime;
            screenText.alpha = Random.Range(0.85f, 1f);
            yield return null;
        }

        screenText.alpha = 1f;
    }

    public void ClearScreen() {
        screenText.text = "";
    }

    public void ShowFinal() {
        finalText.gameObject.SetActive(true);
    }
}
