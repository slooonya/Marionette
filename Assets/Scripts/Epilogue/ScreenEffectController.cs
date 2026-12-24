using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenEffectController : MonoBehaviour {

    [SerializeField] private Image overlay;

    public IEnumerator Blink(int blinks) {
        for (int i = 0; i < blinks; i++) {
            yield return FadeBlink(1f, 0.3f);
            yield return new WaitForSeconds(0.2f);
            yield return FadeBlink(0f, 0.5f);
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator FadeBlink(float target, float duration) {
        float start = overlay.color.a;
        float time = 0;

        while (time < duration) {
            time += Time.deltaTime;
            float a = Mathf.Lerp(start, target, time / duration);

            Color c = overlay.color;
            c.a = a;
            overlay.color = c;

            yield return null;
        }
    }

    public IEnumerator FadeToBlack(float duration) {
        float start = overlay.color.a;
        float time = 0;

        while (time < duration) {
            time += Time.deltaTime;
            float a = Mathf.Lerp(start, 1f, time / duration);

            Color c = overlay.color;
            c.a = a;
            overlay.color = c;

            yield return null;
        }
    }
}
