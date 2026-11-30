using UnityEngine;
using TMPro;
public class Temporizador : MonoBehaviour
{
    public float tiempoRestante = 120;
    public TMP_Text textoTimer;

    // Update is called once per frame
    void Update()
    {
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante < 0)
            {
                tiempoRestante = 0;
            }
            ActualizarTexto(tiempoRestante);
        }
        else
        {
            ActualizarTexto(0);
            GameOver();
        }
    }

    private void ActualizarTexto(float tiempoEnSegundos)
    {
        int tiempoTotal = Mathf.CeilToInt(tiempoEnSegundos);
        int minutos = tiempoTotal / 60;
        int segundos = tiempoTotal % 60;

        textoTimer.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }
    private void GameOver()
    {
        Debug.Log("Te has quedado sin tiempo");
    }
}