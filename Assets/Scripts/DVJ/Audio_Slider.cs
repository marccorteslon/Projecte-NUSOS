using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class Audio_Slider : MonoBehaviour
{
    [SerializeField] private AudioMixer Mixer;
    [SerializeField] private string volumeParameter = "VolumeParameter";

    private float lastSoundTime = -1f;

    private void Start()
    {
        Slider slider = GetComponent<Slider>();
        float value = Mathf.Clamp01(PlayerPrefs.GetFloat(volumeParameter, 1f));

        slider.SetValueWithoutNotify(value);
        ApplyVolume(value);
    }

    public void OnChangeSlider(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(volumeParameter, value);

        if (Time.unscaledTime - lastSoundTime >= 0.1f)
        {
            var audio = Audio_Manager.instancia;

            if (audio != null)
            {
                audio.PlaySFX(audio.sliderSound);
                lastSoundTime = Time.unscaledTime;
            }
        }
    }

    private void ApplyVolume(float value)
    {
        float decibels = 20f * Mathf.Log10(Mathf.Max(value, 0.0001f));
        Mixer.SetFloat(volumeParameter, decibels);
    }
}
