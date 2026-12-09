using UnityEngine;
using TMPro;

// DESCRIPCIÓ: Aquest script s'encarrega de gestionar la visualització dels diàlegs del joc.

// FUNCIONAMENT: Rep un missatge mitjançant la funció MostrarDialeg(), el mostra al panell
// corresponent i permet tancar-lo mitjançant la funció TancarPanell(). No gestiona cap
// interacció ni detecció d'objectes, de manera que es pot utilitzar des de qualsevol altre script.

public class DialogueDisplay : MonoBehaviour
{
    [Header("Panell")]
    public GameObject panell;
    public TMP_Text textPanell;

    void Awake()
    {
        panell.SetActive(false);
    }

    public void MostrarDialeg(string missatge)
    {
        textPanell.text = missatge;
        panell.SetActive(true);
    }

    public void TancarPanell()
    {
        panell.SetActive(false);
    }
}