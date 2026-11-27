using UnityEngine;

public class PuntoRecolectable : MonoBehaviour
{
    [Header("Animación Visual")]
    public float velocidadGiro = 90f;
    public float amplitudFlotacion = 0.12f;
    public float frecuenciaFlotacion = 2.5f;

    private Vector3 posicionBase;
    private bool recolectado = false;

    private void Start()
    {
        posicionBase = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime, Space.World);

        float offsetY = Mathf.Sin(Time.time * frecuenciaFlotacion) * amplitudFlotacion;
        transform.localPosition = new Vector3(posicionBase.x, posicionBase.y + offsetY, posicionBase.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (recolectado) return;

        JugadorController jugador = other.GetComponentInParent<JugadorController>();
        if (jugador != null)
        {
            recolectado = true;
            jugador.SumarPunto();

            GameManagerPuntos gm = GameManagerPuntos.Instancia != null
                ? GameManagerPuntos.Instancia
                : FindFirstObjectByType<GameManagerPuntos>();

            if (gm != null)
            {
                gm.RegistrarPunto();
            }
            else
            {
                Debug.LogWarning("No se encontró GameManagerPuntos en la escena.");
            }

            Destroy(gameObject);
        }
    }
}