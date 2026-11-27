using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    public Transform objetivo; // Arrastra aquí a tu Jugador
    public JugadorController jugadorController; // Para saber si está en el menú o jugando

    [Header("Vista en el Menú (Panorámica arriba)")]
    public Vector3 posicionMenu = new Vector3(0f, 18f, -6f);
    public Vector3 rotacionMenu = new Vector3(65f, 0f, 0f);

    [Header("Vista Jugando (Más zoom al personaje)")]
    public Vector3 offsetJuego = new Vector3(0f, 5.5f, -3.5f); // Menos Y y Z = más zoom
    public Vector3 rotacionJuego = new Vector3(55f, 0f, 0f);

    [Header("Suavizado de transición")]
    public float velocidadTransicion = 5f;

    private void LateUpdate()
    {
        if (objetivo == null) return;

        // Si el jugador NO puede moverse (está en el menú), sube la cámara
        bool enMenu = (jugadorController != null && !jugadorController.puedeMoverse);

        Vector3 destinoPosicion;
        Quaternion destinoRotacion;

        if (enMenu)
        {
            destinoPosicion = posicionMenu;
            destinoRotacion = Quaternion.Euler(rotacionMenu);
        }
        else
        {
            destinoPosicion = objetivo.position + offsetJuego;
            destinoRotacion = Quaternion.Euler(rotacionJuego);
        }

        transform.position = Vector3.Lerp(transform.position, destinoPosicion, velocidadTransicion * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, destinoRotacion, velocidadTransicion * Time.deltaTime);
    }
}