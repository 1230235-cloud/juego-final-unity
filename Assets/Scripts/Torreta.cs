using UnityEngine;

public class Torreta : MonoBehaviour
{
    [Header("Detección y Disparo")]
    public Transform puntoDisparo;
    public GameObject prefabProyectil;
    public float rangoDeteccion = 12f;
    public float cadenciaDisparo = 1.8f;
    public float velocidadGiro = 6f;
    public float alturaObjetivoJugador = 1.0f;

    [Header("Línea de Visión")]
    public LayerMask mascaraObstaculos; // Opcional: deja en Everything o asigna las capas de muros/puertas/jugador

    private Transform objetivoJugador;
    private float temporizadorDisparo;

    private void Start()
    {
        JugadorController jc = FindFirstObjectByType<JugadorController>();
        if (jc != null) objetivoJugador = jc.transform;
    }

    private void Update()
    {
        if (objetivoJugador == null)
        {
            JugadorController jc = FindFirstObjectByType<JugadorController>();
            if (jc != null) objetivoJugador = jc.transform;
            return;
        }

        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position + Vector3.up * 0.8f;
        Vector3 destinoJugador = objetivoJugador.position + Vector3.up * alturaObjetivoJugador;
        Vector3 haciaJugador = destinoJugador - origen;
        float distancia = haciaJugador.magnitude;

        if (distancia <= rangoDeteccion && TieneLineaDeVision(origen, haciaJugador.normalized, distancia))
        {
            Vector3 direccionPlano = objetivoJugador.position - transform.position;
            direccionPlano.y = 0f;

            if (direccionPlano.sqrMagnitude > 0.001f)
            {
                Quaternion rotacionDeseada = Quaternion.LookRotation(direccionPlano);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, velocidadGiro * Time.deltaTime);
            }

            temporizadorDisparo -= Time.deltaTime;
            if (temporizadorDisparo <= 0f)
            {
                Disparar();
                temporizadorDisparo = cadenciaDisparo;
            }
        }
    }

    private bool TieneLineaDeVision(Vector3 origen, Vector3 direccion, float distancia)
    {
        LayerMask mask = mascaraObstaculos.value == 0 ? Physics.DefaultRaycastLayers : mascaraObstaculos;

        RaycastHit[] hits = Physics.RaycastAll(origen, direccion, distancia, mask, QueryTriggerInteraction.Ignore);
        if (hits.Length == 0) return true;

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            // Ignora la propia torreta y sus hijos
            if (hit.transform.IsChildOf(transform))
                continue;

            // Ignora proyectiles enemigos
            if (hit.collider.CompareTag("ProyectilEnemigo"))
                continue;

            // Si lo primero sólido/relevante en el camino es el jugador, hay línea de visión
            if (hit.collider.GetComponentInParent<JugadorController>() != null)
                return true;

            // Cualquier muro, puerta u otro obstáculo bloquea la visión
            return false;
        }

        return true;
    }

    private void Disparar()
    {
        if (prefabProyectil == null || puntoDisparo == null) return;

        Instantiate(prefabProyectil, puntoDisparo.position, puntoDisparo.rotation);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        if (objetivoJugador != null)
        {
            Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position + Vector3.up * 0.8f;
            Vector3 destinoJugador = objetivoJugador.position + Vector3.up * alturaObjetivoJugador;
            Vector3 haciaJugador = destinoJugador - origen;
            float distancia = haciaJugador.magnitude;

            if (distancia <= rangoDeteccion)
            {
                bool visible = TieneLineaDeVision(origen, haciaJugador.normalized, distancia);
                Gizmos.color = visible ? Color.green : Color.yellow;
                Gizmos.DrawLine(origen, destinoJugador);
            }
        }
    }
}