
using UnityEngine;
using UnityEngine.InputSystem;

public class InfoVaixell : MonoBehaviour
{

    private static InfoVaixell objecteActual; // S'assigna a sí mateix (perqué puguem utilitzar l'script varies vegades en una escena



    [TextArea]
    public string missatge; // Variable del contingut del text

    public RectTransform tooltipPanel;
    public TMPro.TMP_Text tooltipText; // Variable del text

    public Vector2 offset = new Vector2(20f, -20f);

    private Camera cameraPrincipal;
    private Collider2D colider;
    private bool ratoliSobreObjecte;

    private void Awake()
    {
        cameraPrincipal = Camera.main;
        colider = GetComponent<Collider2D>();

        tooltipPanel.gameObject.SetActive(false); // A l'iniciar l'escena, el panell s'oculta
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 posicioPantalla = Mouse.current.position.ReadValue(); // Llegim la posició del ratolí

        Vector2 posicioMon = cameraPrincipal.ScreenToWorldPoint(posicioPantalla);

        bool ratoliSobreObjecte = colider.OverlapPoint(posicioMon);

        if (ratoliSobreObjecte) // Si el ratolí està sobre l'objecte, activa el panell, tenint en compte va variable offset configurable
        {
            objecteActual = this;

            tooltipText.text = missatge;
            tooltipPanel.gameObject.SetActive(true);
            tooltipPanel.position = posicioPantalla + offset;
        }
        else if (objecteActual == this)
        {
            tooltipPanel.gameObject.SetActive(false);
            objecteActual = null;
        }
    }
}
