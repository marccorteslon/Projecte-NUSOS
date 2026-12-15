using UnityEngine;
using UnityEngine.UI;

public class Brightness_Slider : MonoBehaviour
{
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Image darkLayer;

    private const string brightnessClue = "Brightness";

    private static Image persistentDarkLayer;

    private void Awake()
    {
        if (persistentDarkLayer == null)
        {
            GameObject brightnessCanvas = new GameObject("BrightnessCanvas");

            Canvas canvas = brightnessCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            darkLayer.transform.SetParent(brightnessCanvas.transform, false);
            darkLayer.raycastTarget = false;
            persistentDarkLayer = darkLayer;

            DontDestroyOnLoad(brightnessCanvas);
        }
        else
        {
            Destroy(darkLayer.gameObject);
            darkLayer = persistentDarkLayer;
        }
    }

    private void OnEnable()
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
