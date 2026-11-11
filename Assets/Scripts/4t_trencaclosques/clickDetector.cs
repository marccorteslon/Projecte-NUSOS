using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ClickDetector : MonoBehaviour
{

    public GameObject CO2;
    public GameObject Oxigen;
    public GameObject Vapor;

    public TextMeshProUGUI debugText; // El text per el debug

    public Camera camara;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (camara == null)
        {
            camara = Camera.main; // Assignar la càmara
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) // Detectar el click
        {
            Vector2 screenPosition = Mouse.current.position.ReadValue();

            Vector3 mousePosition = camara.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, Mathf.Abs(camara.transform.position.z))); // Comprovar on hem fet el click
            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (hit != null)
            {
                Transform objectTouched = hit.transform;

                if (IsObject(CO2, objectTouched)) // El que passarà quan clickem (de moment es un debug)
                {
                    debugText.text = "Correcte";
                }
                else if (IsObject(Oxigen, objectTouched) || IsObject(Vapor, objectTouched))
                {
                    debugText.text = "Incorrecte";
                }
            }
        }
    }

    bool IsObject(GameObject objectiu, Transform objectTouched)
    {
        return objectiu != null && (objectTouched == objectiu.transform || objectTouched.IsChildOf(objectiu.transform));
    }
}
