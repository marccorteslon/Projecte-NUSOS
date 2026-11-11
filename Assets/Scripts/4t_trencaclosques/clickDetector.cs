using UnityEngine;
using UnityEngine.InputSystem;

public class clickDetector : MonoBehaviour
{

    public GameObject CO2;
    public GameObject Oxigen;
    public GameObject Vapor;

    public Camera camara;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 screenPosition = Mouse.current.position.ReadValue();

            Vector3 mousePosition = camara.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, Mathf.Abs(camara.transform.position.z)));
            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (hit != null)
            {
                Transform objectTouched = hit.transform;

                if (IsObject(CO2, objectTouched))
                {
                    Debug.Log("Correcte!");
                }
                else if (IsObject(Oxigen, objectTouched) || IsObject(Vapor, objectTouched))
                {
                    Debug.Log("Incorrecte!");
                }
            }
        }
    }

    bool IsObject(GameObject objectiu, Transform objectTouched)
    {
        return objectiu != null && (objectTouched == objectiu.transform || objectTouched.IsChildOf(objectiu.transform));
    }
}
