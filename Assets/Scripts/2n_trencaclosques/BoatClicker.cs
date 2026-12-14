using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

// DESCRIPCIÓ: Aquest script s'encarrega de detectar els clics sobre diferents objectes
// del joc, determinar si són correctes o incorrectes i comptabilitzar els remolcadors trobats.

// FUNCIONAMENT: Comprova si l'objecte seleccionat pertany a la llista d'objectes correctes
// o incorrectes. Segons el resultat, mostra el diàleg corresponent mitjançant DialogueDisplay.
// Quan es clica un objecte correcte per primera vegada, incrementa el comptador de
// remolcadors trobats. Cada objecte només es pot comptabilitzar una vegada.

public class BoatClicker : MonoBehaviour
{
    [Header("Objectes correctes")]
    public GameObject[] objectesCorrectes;

    [Header("Objectes incorrectes")]
    public GameObject[] objectesIncorrectes;

    [Header("Diàlegs")]
    [TextArea] public string dialegCorrecte;
    [TextArea] public string dialegIncorrecte;

    [Header("Gestor de diàlegs")]
    public DialogueDisplay gestorDialegs;

    [Header("Comptador")]
    public TMP_Text textComptador;

    private int remolcadorsTrobats = 0;

    // Registra els objectes correctes que ja s'han comptabilitzat
    private HashSet<GameObject> objectesComptats = new HashSet<GameObject>();

    public Camera camera;

    void Start()
    {
        if (camera == null)
        {
            camera = Camera.main;
        }

        ActualitzarComptador();
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Evitem detectar clics sobre els elements de la interfície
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

                GameObject objecteCorrecte = TrobarObjecte(objectesCorrectes, objecteTocat);

                if (objecteCorrecte != null)
                {
                    gestorDialegs.MostrarDialeg(dialegCorrecte);

                    // Només comptabilitzem l'objecte si encara no s'havia trobat
                    if (objectesComptats.Add(objecteCorrecte))
                    {
                        remolcadorsTrobats++;
                        ActualitzarComptador();
                    }
                }
                else if (TrobarObjecte(objectesIncorrectes, objecteTocat) != null)
                {
                    gestorDialegs.MostrarDialeg(dialegIncorrecte);
                }
            }
        }
    }

    GameObject TrobarObjecte(GameObject[] llista, Transform objecteTocat)
    {
        foreach (GameObject objectiu in llista)
        {
            if (objectiu != null &&
                (objecteTocat == objectiu.transform || objecteTocat.IsChildOf(objectiu.transform)))
            {
                return objectiu;
            }
        }

        return null;
    }

    void ActualitzarComptador()
    {
        textComptador.text = "Remolcadors trobats: " + remolcadorsTrobats;
    }
}
