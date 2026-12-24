using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour {

    public enum VolumeType { SFX, Music }

    [SerializeField] private VolumeType volumeType;
    [SerializeField] private Slider slider;

    private void Start() {
        slider.onValueChanged.RemoveAllListeners();

        if (volumeType == VolumeType.SFX) {
            slider.value = AudioManager.Instance.GetSFXVolume();
            slider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
        } else {
            slider.value = AudioManager.Instance.GetMusicVolume();
            slider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
        }
    }
}