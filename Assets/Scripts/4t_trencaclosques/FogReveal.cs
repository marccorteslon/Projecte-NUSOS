using UnityEngine;
using UnityEngine.InputSystem;

public class FogReveal : MonoBehaviour
{
    public Camera cam;
    public Transform antenna;

    public float revealRadius = 1.5f;
    public float fadeSpeed = 0.8f;

    public float reappearDelay = 3f;
    public float reappearSpeed = 0.5f;

    private SpriteRenderer[] fogPatches;
    private bool[] revealed;
    private float[] timers;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        fogPatches = GetComponentsInChildren<SpriteRenderer>();

        revealed = new bool[fogPatches.Length];
        timers = new float[fogPatches.Length];
    }

    void Update()
    {
        if (Mouse.current == null || cam == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            -cam.transform.position.z
        );

        Vector3 worldPosition = cam.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;

        if (antenna != null)
            antenna.position = worldPosition;

        for (int i = 0; i < fogPatches.Length; i++)
        {
            float distance = Vector2.Distance(
                worldPosition,
                fogPatches[i].transform.position
            );

            // Detecta si la antena descobreix el núvol
            if (distance <= revealRadius && !revealed[i])
            {
                revealed[i] = true;
                timers[i] = 0f;
                fogPatches[i].enabled = true;
            }

            Color color = fogPatches[i].color;

            if (revealed[i])
            {
                // Fa desaparèixer la boira
                color.a = Mathf.MoveTowards(
                    color.a,
                    0f,
                    fadeSpeed * Time.deltaTime
                );

                if (color.a <= 0.01f)
                {
                    color.a = 0f;
                    timers[i] += Time.deltaTime;

                    // Espera abans de tornar a aparèixer
                    if (timers[i] >= reappearDelay)
                    {
                        revealed[i] = false;
                    }
                }
            }
            else
            {
                // Fa reapareixer la boira
                color.a = Mathf.MoveTowards(
                    color.a,
                    1f,
                    reappearSpeed * Time.deltaTime
                );
            }

            fogPatches[i].color = color;
        }
    }
}
