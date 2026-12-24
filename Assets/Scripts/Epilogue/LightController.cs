using UnityEngine.UI;
using UnityEngine;
using System.Collections;

public class LightController : MonoBehaviour {

    [SerializeField] private Light sceneLight;
    [SerializeField] private Image overlay;

    private float baseIntensity;
    private Color baseColor;

    private void Awake() {
        baseIntensity = sceneLight.intensity;
        baseColor = sceneLight.color;
    }

    public IEnumerator Intensify(int step) {
        float t = step / 5f;

        float targetIntensity = Mathf.Lerp(baseIntensity, baseIntensity * 0.4f, t);

        Color deepRed = new Color(1f, 0.02f, 0.02f);
        Color targetColor = Color.Lerp(baseColor, deepRed, t * 1.5f);

        float startIntensity = sceneLight.intensity;
        Color startColor = sceneLight.color;

        float startAlpha = overlay.color.a;
        float targetAlpha = Mathf.Lerp(0f, 0.6f, t);

        float time = 0;

        while (time < 2f) {
            time += Time.deltaTime;
            float lerp = time / 2f;

            sceneLight.intensity = Mathf.Lerp(startIntensity, targetIntensity, lerp);
            sceneLight.intensity += Random.Range(-0.05f, 0.05f);

            sceneLight.color = Color.Lerp(startColor, targetColor, lerp);

            float a = Mathf.Lerp(startAlpha, targetAlpha, lerp);
            a += Random.Range(0f, 0.01f);

            Color c = overlay.color;
            c.a = a;
            overlay.color = c;

            yield return null;
        }
    }

}
