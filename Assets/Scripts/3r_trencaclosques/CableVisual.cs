
using UnityEngine;
public class CableVisual : MonoBehaviour
{
    public RectTransform origen;
    public RectTransform extremo;

    private LineRenderer linea;

    void Awake()
    {
        linea = GetComponent<LineRenderer>();
        linea.positionCount = 2;
    }

    void Update()
    {
        linea.SetPosition(0, origen.position);
        linea.SetPosition(1, extremo.position);
    }
}
