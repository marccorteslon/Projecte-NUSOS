using UnityEngine;
using UnityEngine.InputSystem;

public class Pause_Manager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;

    private bool onPause;
    private float timeScaleBeforePause;

    private Audio_Manager audioManager;

    private void Start()
    {
        audioManager = Audio_Manager.instancia;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (optionsPanel.activeInHierarchy)
                return;

            if (pausePanel.activeSelf)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }

        timeScaleBeforePause = Time.timeScale;
        onPause = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }

        if (!onPause)
            return;

        onPause = false;
        Time.timeScale = timeScaleBeforePause;
        pausePanel.SetActive(false);
    }
}
