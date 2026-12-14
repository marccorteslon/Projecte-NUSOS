using UnityEngine;

public class Pause_Manager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;

    private bool onPause;
    private float timeScaleBeforePause;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) || optionsPanel.activeInHierarchy)
            return;

        if (onPause)
            Resume();
        else
            Pause();
    }

    private void Pause()
    {
        timeScaleBeforePause = Time.timeScale;
        onPause = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!onPause)
            return;

        onPause = false;
        Time.timeScale = timeScaleBeforePause;
        pausePanel.SetActive(false);
    }
}
