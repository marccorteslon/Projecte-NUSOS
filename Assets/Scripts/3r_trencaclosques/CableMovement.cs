
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

public class CableDrag : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler

{
    public TextMeshProUGUI debugText; // El text del debug

    private RectTransform rectTransform; // Transform de la imatge UI

    private Canvas canvas; // Referencia del Canvas de la imatge

    public RectTransform[] objetivos; // Un llistat de objectius on hem de portar la imatge

    public RectTransform objetivoCorrecto; // El objecte de la conexio correcta

    private Vector2 posicionOriginal; // La posicio de on surt el cable

    private bool conectado = false; 

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>(); // Obtenir el RectTransform del propi objecte

        canvas = GetComponentInParent<Canvas>(); // Obtenir el Canvas al que pertany la imatge

        posicionOriginal = rectTransform.anchoredPosition; //Guardar la posicio de on surt el cable
    }

    public void OnBeginDrag(PointerEventData eventData) // S'executa quan començem a arrossegar la imatge
    {
        transform.SetAsLastSibling(); // Col.loca la imatge al final de la gerarquía del Canvas perqué es mostri sobre els altres
    }

    public void OnDrag(PointerEventData eventData) // S'executa continuament mentre arrosseguem la imatge
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor; // Movem la imatge seguint el desplaçament del ratolí i dividim entre l'escala del Canvas per ajustar el moviment
    }

    public void OnEndDrag(PointerEventData eventData) // S'executa quan deixem anar la imatge
    {
        bool encontrado = false;

        foreach (RectTransform objetivo in objetivos) // Mira en la llista de arrays si on deixa anar la conexio es un punt valid
        {
            if (RectTransformUtility.RectangleContainsScreenPoint
                (objetivo, eventData.position, eventData.pressEventCamera))  // Comprovem si la imatge està sobre l'objectiu
            {
                encontrado = true;
                if (objetivo == objetivoCorrecto)
                {
                    debugText.text = "Correcte";
                }
                else
                {
                    debugText.text = "Incorrecte";
                }
                break;
            }
        }

        if (encontrado)
        {
            conectado = true;
        }
        else
        {
            rectTransform.anchoredPosition = posicionOriginal; // Si no troba res retorna a la posicio original
            conectado = false;
        }
    }
}
