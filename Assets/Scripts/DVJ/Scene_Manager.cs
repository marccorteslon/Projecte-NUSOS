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

    }

    public void ChangeScene(string SceneName)
    {
        Debug.Log("Change_Scene");
        SceneManager.LoadScene(SceneName);
    }

    public void GameExit()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}