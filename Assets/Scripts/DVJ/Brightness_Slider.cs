using UnityEngine;
using UnityEngine.UI;

public class Brightness_Slider : MonoBehaviour
{
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Image darkLayer;

    private const string brightnessClue = "Brightness";

    private void Start()
    {
        float brillo = Mathf.Clamp01(PlayerPrefs.GetFloat(brightnessClue, 1f));

        brightnessSlider.SetValueWithoutNotify(brillo);
        Applybrightness(brillo);
    }

    public void OnChangeSlider(float brillo)
    {
        Applybrightness(brillo);
        PlayerPrefs.SetFloat(brightnessClue, brillo);
    }

    private void Applybrightness(float brillo)
    {
        float oscuridad = (1f - brillo) * 0.8f;
        darkLayer.color = new Color(0f, 0f, 0f, oscuridad);
    }
}
