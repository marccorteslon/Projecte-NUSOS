using UnityEngine;
using UnityEngine.EventSystems;

//EN DESENVOLUPAMENT: Aquest script encara está en desenvolupament, falta que funcioni la detecció de l'objectiu

public class UI_Drag : MonoBehaviour, IBeginDragHandler, IDragHandler
{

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
        if (RectTransformUtility.RectangleContainsScreenPoint
            (objective, eventData.position, eventData.pressEventCamera)) // Comprovem si la imatge està sobre l'objectiu
        {
            Debug.Log("Correcte"); // Falta fer la logica del que passa quan acertes
        }
    }
}
