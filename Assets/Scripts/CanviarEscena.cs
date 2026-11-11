
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviarEscena : MonoBehaviour
{
    public string nomEscena; // El nom de l'escena a la que voldrem canviar

    public void ChangeScene() // Funció per canviar l'escena
    {
        SceneManager.LoadScene(nomEscena);
    }
}
