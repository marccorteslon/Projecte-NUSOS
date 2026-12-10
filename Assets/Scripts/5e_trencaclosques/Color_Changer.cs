using UnityEngine;
using UnityEngine.UI;

public class Color_Changer : MonoBehaviour
{

    public CableDrag scriptCable;  
    public Image imagenACambiar;  

    public Color colorEncendido = Color.green;
    public Color colorApagado = Color.white;

    void Update()
    {
        if (scriptCable == null || imagenACambiar == null)
            return;

        if (scriptCable.encender)
        {
            imagenACambiar.color = colorEncendido;
        }
        else
        {
            imagenACambiar.color = colorApagado;
        }
    }
}
