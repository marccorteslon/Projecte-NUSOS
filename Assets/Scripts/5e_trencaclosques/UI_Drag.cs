using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

// DESCRIPCIÓ: Aquest script s'encarrega de gestionar la part del trencaclosques 5 en la que arrossegues els sensors als vaixells
// FUNCIONAMENT: Aquest script s'ha d'aplicar a cada sensor (element UI) i s'ha d'assignar on vols que vagi posat el sensor
// Aquest script s'està utilitzant als trencaclosques 3 i 5

public class UI_Drag : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{

    public TextMeshProUGUI debugText; // El text del debug

    private RectTransform rectTransform; // Transform de la imatge UI

    private Canvas canvas; // Referencia del Canvas de la imatge

    public RectTransform objective; // L'objectiu on hem de portar la imatge

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>(); // Obtenir el RectTransform del propi objecte

        canvas = GetComponentInParent<Canvas>(); // Obtenir el Canvas al que pertany la imatge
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
        Vector2 imageCenter = RectTransformUtility.WorldToScreenPoint
            (eventData.pressEventCamera, rectTransform.position);

        if (RectTransformUtility.RectangleContainsScreenPoint
            (objective, eventData.position, eventData.pressEventCamera)) // Comprovem si la imatge està sobre l'objectiu
        {
            debugText.text = "Correcte"; // Text de la pregunta
        } 

        else
        {
            debugText.text = "Inorrecte"; // Text de la pregunta
        }
    }
}

