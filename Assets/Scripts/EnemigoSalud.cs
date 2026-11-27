using UnityEngine;

public class EnemigoSalud : MonoBehaviour
{
    public int vidaMaxima = 1;
    private int vidaActual;

    private void Awake()
    {
        vidaActual = vidaMaxima;
    }

    public void RecibirDanio(int cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            Destroy(gameObject);
        }
    }
}