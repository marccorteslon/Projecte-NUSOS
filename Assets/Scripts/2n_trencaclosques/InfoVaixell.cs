
using UnityEngine;
using UnityEngine.InputSystem;

public class InfoVaixell : MonoBehaviour
{

    private static InfoVaixell objecteActual;


    [Header("Text")]
    [TextArea]
    public string missatge;

    [Header("UI")]
    public RectTransform tooltipPanel;
    public TMPro.TMP_Text tooltipText;

    [Header("Posició")]
    public Vector2 offset = new Vector2(20f, -20f);

    private Camera cameraPrincipal;
    private Collider2D colider;
    private bool ratoliSobreObjecte;

    private void Awake()
    {
        cameraPrincipal = Camera.main;
        colider = GetComponent<Collider2D>();

        tooltipPanel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 posicioPantalla = Mouse.current.position.ReadValue();

        Vector2 posicioMon = cameraPrincipal.ScreenToWorldPoint(posicioPantalla);

        bool ratoliSobreObjecte = colider.OverlapPoint(posicioMon);

        if (ratoliSobreObjecte)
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
