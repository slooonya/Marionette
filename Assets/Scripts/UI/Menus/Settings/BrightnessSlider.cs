using UnityEngine;
using UnityEngine.UI;

public class BrightnessSlider : MonoBehaviour {

    [SerializeField] private Image overlay;
    [SerializeField] private Slider slider;

    private void Awake() {
        float value = PlayerPrefs.GetFloat("Brightness", 0.8f);
        slider.value = value;
        SetBrightness(value);

        slider.onValueChanged.AddListener(SetBrightness);
    }

    public void SetBrightness(float value) {
        float  minBrightness = 0.2f;
        value = Mathf.Clamp(value, minBrightness, 1f);

        Color c = overlay.color;
        c.a = 1 - value;
        overlay.color = c;

        PlayerPrefs.SetFloat("Brightness", value);
        PlayerPrefs.Save();
    }
}
