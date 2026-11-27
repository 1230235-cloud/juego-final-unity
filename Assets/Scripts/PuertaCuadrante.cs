using UnityEngine;

public class PuertaCuadrante : MonoBehaviour
{
    [Header("Configuración de la Puerta")]
    [Tooltip("ID del cuadrante al que pertenece: 1, 2 o 3")]
    public int idCuadrante = 1;
    public bool empiezaCerrada = true;
    public GameObject objetoVisualPuerta; // El muro 3D o reja física

    private Collider col;

    private void Awake()
    {
        col = GetComponent<Collider>();
        ActualizarEstadoPuerta();
    }

    private void ActualizarEstadoPuerta()
    {
        if (col != null) col.isTrigger = !empiezaCerrada; // Sólido si está cerrada, atraviesa si está abierta
        if (objetoVisualPuerta != null) objetoVisualPuerta.SetActive(empiezaCerrada);
    }

    public void AbrirPuerta()
    {
        empiezaCerrada = false;
        ActualizarEstadoPuerta();
    }

    public void CerrarPuerta()
    {
        empiezaCerrada = true;
        ActualizarEstadoPuerta();
    }

    private void OnTriggerExit(Collider other)
    {
        JugadorController jugador = other.GetComponentInParent<JugadorController>();
        if (jugador != null)
        {
            // Bloquea el paso permanentemente al salir hacia adelante para evitar retroceso
            Vector3 direccionSalida = (jugador.transform.position - transform.position).normalized;
            if (Vector3.Dot(transform.forward, direccionSalida) > 0f)
            {
                CerrarPuerta();
            }
        }
    }
}