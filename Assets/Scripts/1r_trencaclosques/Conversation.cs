
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class Conversations : MonoBehaviour
{
    [Header("Objectes")]
    public GameObject exemple1; // Els personatges
    public GameObject exemple2;

    [Header("Missatges")]
    [TextArea] public string textExemple1; // Text que dirá cada personatge
    [TextArea] public string textExemple2;

    [Header("Panell")]
    public GameObject panell; // El panell que apareixerà
    public TMP_Text textPanell;

    public Camera camara;

    void Start()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }

        panell.SetActive(false);
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Evitem detectar clics sobre els botons de la interfície
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector2 screenPosition = Mouse.current.position.ReadValue();

            Vector3 mousePosition = camara.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, Mathf.Abs(camara.transform.position.z))
            );

            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (hit != null)
            {
                Transform objectTouched = hit.transform;

                if (IsObject(exemple1, objectTouched))
                {
                    MostrarDialeg(textExemple1);
                }
                else if (IsObject(exemple2, objectTouched))
                {
                    MostrarDialeg(textExemple2);
                }
            }
        }
    }

    void MostrarDialeg(string missatge)
    {
        textPanell.text = missatge;
        panell.SetActive(true);
    }

    public void TancarPanell()
    {
        panell.SetActive(false);
    }

    bool IsObject(GameObject objectiu, Transform objectTouched)
    {
        return objectiu != null &&
            (objectTouched == objectiu.transform || objectTouched.IsChildOf(objectiu.transform));
    }
}
