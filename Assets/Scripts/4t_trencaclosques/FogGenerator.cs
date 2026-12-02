using UnityEngine;

public class FogGenerator : MonoBehaviour
{
    public SpriteRenderer fogPrefab;
    public int fogAmount = 100;

    public Vector2 areaSize = new Vector2(20f, 10f);

    public Vector2 scaleRange = new Vector2(0.8f, 2f);
    public Vector2 alphaRange = new Vector2(0.5f, 0.9f);

    void Awake()
    {
        GenerateFog();
    }

    void GenerateFog()
    {
        if (fogPrefab == null)
        {
            Debug.LogError("No has assignat el prefab de la boira!");
            return;
        }

        for (int i = 0; i < fogAmount; i++)
        {
            // Crea el núvol com a fill d'aquest objecte
            SpriteRenderer fog = Instantiate(fogPrefab, transform);

            // Posició aleatòria dins de l'àrea
            float randomX = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
            float randomY = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);

            fog.transform.localPosition = new Vector3(randomX, randomY, 0f);

            // Escala aleatòria
            float randomScale = Random.Range(scaleRange.x, scaleRange.y);

            fog.transform.localScale = fogPrefab.transform.localScale * randomScale;

            // Rotació aleatòria
            fog.transform.localRotation = Quaternion.Euler(
                0f,
                0f,
                Random.Range(0f, 360f)
            );

            // Transparència aleatòria
            Color color = fog.color;
            color.a = Random.Range(alphaRange.x, alphaRange.y);
            fog.color = color;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(areaSize.x, areaSize.y, 0f)
        );
    }
}
