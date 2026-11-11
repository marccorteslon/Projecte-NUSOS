
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviarEscena : MonoBehaviour
{
    public string nomEscena;

    public void ChangeScene()
    {
        SceneManager.LoadScene(nomEscena);
    }
}
