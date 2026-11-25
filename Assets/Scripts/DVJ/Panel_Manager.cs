using UnityEngine;

public class Panel_Manager : MonoBehaviour
{
    Audio_Manager audio_Manager;

    private void Start()
    {
        audio_Manager = Audio_Manager.instancia;
    }

    public void ShowPanel(GameObject panel)
    {
        panel.SetActive(true);
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }
    }

    public void HidePanel(GameObject panel)
    {
        panel.SetActive(false);
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }
    }

    public void TogglePanel(GameObject panel)
    {
        panel.SetActive(!panel.activeSelf);
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }
    }
}
