using UnityEngine;
using TMPro;
using System.Collections;

// DESCRIPCIÓ: Aquest script s'encarrega de gestionar la visualització dels diàlegs del joc.

// FUNCIONAMENT: Rep un missatge mitjançant la funció MostrarDialeg(), el mostra al panell
// corresponent amb una animació d'entrada i fa aparèixer el text lletra a lletra.
// També permet tancar el panell mitjançant la funció TancarPanell().

public class DialogueDisplay : MonoBehaviour
{
    [Header("Panell")]
    public GameObject panell;
    public TMP_Text textPanell;

    [Header("Animació del panell")]
    public float distanciaEntrada = 150f;
    public float duradaEntrada = 0.35f;

    [Header("Animació del text")]
    public float velocitatText = 35f;

    private RectTransform panelRect;
    private Vector2 posicioFinal;

    private Coroutine animacioPanel;
    private Coroutine animacioText;

    void Awake()
    {
        panelRect = panell.GetComponent<RectTransform>();

        posicioFinal = panelRect.anchoredPosition;

        panell.SetActive(false);
    }

    public void MostrarDialeg(string missatge)
    {
        // Aturar animacions anteriors
        if (animacioPanel != null)
            StopCoroutine(animacioPanel);

        if (animacioText != null)
            StopCoroutine(animacioText);

        // Activar el panell
        panell.SetActive(true);

        // Preparar el panell perquè comenci des de baix
        panelRect.anchoredPosition = posicioFinal + Vector2.down * distanciaEntrada;

        // Preparar el text
        textPanell.text = missatge;
        textPanell.ForceMeshUpdate();
        textPanell.maxVisibleCharacters = 0;

        // Iniciar les dues animacions simultàniament
        animacioPanel = StartCoroutine(AnimarPanell());
        animacioText = StartCoroutine(EscriureText());
    }

    IEnumerator AnimarPanell()
    {
        float temps = 0f;

        while (temps < duradaEntrada)
        {
            temps += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(temps / duradaEntrada);

            // Suavitzar el moviment
            t = t * t * (3f - 2f * t);

            panelRect.anchoredPosition = Vector2.Lerp(
                posicioFinal + Vector2.down * distanciaEntrada,
                posicioFinal,
                t
            );

            yield return null;
        }

        panelRect.anchoredPosition = posicioFinal;
    }

    IEnumerator EscriureText()
    {
        int totalLletres = textPanell.textInfo.characterCount;

        float espera = 1f / Mathf.Max(1f, velocitatText);

        for (int i = 0; i < totalLletres; i++)
        {
            textPanell.maxVisibleCharacters = i + 1;

            yield return new WaitForSecondsRealtime(espera);
        }
    }

    public void TancarPanell()
    {
        // Aturar les animacions
        if (animacioPanel != null)
            StopCoroutine(animacioPanel);

        if (animacioText != null)
            StopCoroutine(animacioText);

        // Restaurar la posició original i tancar
        panelRect.anchoredPosition = posicioFinal;
        panell.SetActive(false);
    }
}
