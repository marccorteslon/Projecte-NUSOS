using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Localization;

// DESCRIPCIÓ: Aquest script s'encarrega de gestionar les interaccions amb els personatges
// mitjançant els clics del ratolí.

// FUNCIONAMENT: Detecta quan es fa clic sobre un personatge, comprova quin objecte s'ha
// seleccionat i obté el seu missatge corresponent des del sistema de Localization.
// Després, envia el text a DialogueDisplay perquè el mostri per pantalla.

public class Conversations : MonoBehaviour
{
    [Header("Objectes")]
    public GameObject exemple1;
    public GameObject exemple2;

    [Header("Missatges (Localization)")]
    public LocalizedString textExemple1;
    public LocalizedString textExemple2;

    [Header("Gestor de diàlegs")]
    public DialogueDisplay gestorDialegs;

    public Camera camera;

    void Start()
    {
        if (camera == null)
        {
            camera = Camera.main;
        }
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

            Vector2 posicioPantalla = Mouse.current.position.ReadValue();

            Vector3 posicioMouse = camera.ScreenToWorldPoint(
                new Vector3(posicioPantalla.x, posicioPantalla.y, Mathf.Abs(camera.transform.position.z))
            );

            Collider2D objecteDetectat = Physics2D.OverlapPoint(posicioMouse);

            if (objecteDetectat != null)
            {
                Transform objecteTocat = objecteDetectat.transform;

                if (EsObjecte(exemple1, objecteTocat))
                {
                    gestorDialegs.MostrarDialeg(textExemple1.GetLocalizedString());
                }
                else if (EsObjecte(exemple2, objecteTocat))
                {
                    gestorDialegs.MostrarDialeg(textExemple2.GetLocalizedString());
                }
            }
        }
    }

    bool EsObjecte(GameObject objectiu, Transform objecteTocat)
    {
        return objectiu != null &&
            (objecteTocat == objectiu.transform || objecteTocat.IsChildOf(objectiu.transform));
    }
}
