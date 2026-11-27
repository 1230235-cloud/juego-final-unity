using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{
    public Transform[] waypoints;
    public float velocidad = 2.2f;
    public float velocidadRotacion = 10f;

    private int indiceActual = 0;
    private int direccionIndice = 1; // 1 = avanza (A->B->C), -1 = regresa (C->B->A)

    private void Start()
    {
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
        }
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform objetivo = waypoints[indiceActual];
        if (objetivo == null) return;

        Vector3 destino = new Vector3(objetivo.position.x, transform.position.y, objetivo.position.z);
        Vector3 direccion = (destino - transform.position).normalized;

        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, velocidadRotacion * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.1f)
        {
            // Si llega al último waypoint, invierte el sentido hacia atrás
            if (indiceActual >= waypoints.Length - 1)
            {
                direccionIndice = -1;
            }
            // Si regresa al primero, vuelve a avanzar hacia adelante
            else if (indiceActual <= 0)
            {
                direccionIndice = 1;
            }

            indiceActual += direccionIndice;
        }
    }

    // Dibuja solo el camino en L/pasillo (sin la línea diagonal de cierre)
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Gizmos.DrawSphere(waypoints[i].position, 0.15f);

            if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }
}