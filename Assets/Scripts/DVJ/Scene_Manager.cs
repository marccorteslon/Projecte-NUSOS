using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Manager : MonoBehaviour
{
    public static Scene_Manager instancia { get; private set; }
    private Audio_Manager audioManager;

    void Awake()
    {

    }

    private void Start()
    {
        audioManager = Audio_Manager.instancia;
    }

    public void ChangeScene(string SceneName)
    {
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }
        SceneManager.LoadScene(SceneName);
    }

    public void GameExit()
    {
        var audio = Audio_Manager.instancia;
        if (audio != null)
        {
            audio.PlaySFX(audio.buttonClick);
        }
        Debug.Log("Exit Game");
        Application.Quit();
    }
}