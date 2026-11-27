using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProyectilEnemigo : MonoBehaviour
{
    [Header("Movimiento del Proyectil")]
    public float velocidad = 12f;
    public float tiempoVida = 10f; // Aumentado para trayectos largos
    public float radioImpacto = 0.35f;
    public float distanciaMatarJugador = 1.1f;

    [Header("Depuración")]
    public bool mostrarLogsTrayecto = false;

    private Rigidbody rb;
    private Vector3 posicionAnterior;
    private Transform jugadorTransform;
    private JugadorController jugadorController;
    private bool yaImpacto = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = radioImpacto;
            sphere.isTrigger = true;
        }
        else if (col is MeshCollider meshCol)
        {
            if (meshCol.sharedMesh != null)
            {
                meshCol.convex = true;
                meshCol.isTrigger = true;
            }
        }
        else
        {
            col.isTrigger = true;
        }
    }

    private void Start()
    {
        posicionAnterior = transform.position;

        jugadorController = FindFirstObjectByType<JugadorController>();
        if (jugadorController != null)
        {
            jugadorTransform = jugadorController.transform;
        }

        Destroy(gameObject, tiempoVida);
    }

    private void FixedUpdate()
    {
        if (yaImpacto) return;

        if (JugadorCerca())
        {
            MatarJugadorYDestruir();
            return;
        }

        Vector3 siguientePosicion = transform.position + transform.forward * (velocidad * Time.fixedDeltaTime);

        if (EvaluarTrayecto(posicionAnterior, siguientePosicion))
        {
            return;
        }

        transform.position = siguientePosicion;
        rb.MovePosition(siguientePosicion);
        posicionAnterior = siguientePosicion;

        if (JugadorCerca())
        {
            MatarJugadorYDestruir();
        }
    }

    private bool JugadorCerca()
    {
        if (jugadorTransform == null)
        {
            jugadorController = FindFirstObjectByType<JugadorController>();
            if (jugadorController != null)
                jugadorTransform = jugadorController.transform;
        }

        if (jugadorTransform == null) return false;

        Vector3 centroJugador = jugadorTransform.position + Vector3.up * 0.9f;
        float distHorizontal = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(centroJugador.x, centroJugador.z)
        );
        float distVertical = Mathf.Abs(transform.position.y - centroJugador.y);

        return distHorizontal <= distanciaMatarJugador && distVertical <= 1.35f;
    }

    private bool EvaluarTrayecto(Vector3 inicio, Vector3 fin)
    {
        float distancia = Vector3.Distance(inicio, fin);
        if (distancia <= 0.0001f) return false;

        Vector3 direccion = (fin - inicio) / distancia;
        RaycastHit[] hits = Physics.SphereCastAll(
            inicio,
            radioImpacto,
            direccion,
            distancia,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        if (hits.Length == 0) return false;

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.GetComponentInParent<Torreta>() != null)
                continue;

            if (hit.collider.CompareTag("ProyectilEnemigo"))
                continue;

            JugadorController jug = hit.collider.GetComponentInParent<JugadorController>();
            if (jug != null || hit.collider.CompareTag("Player"))
            {
                jugadorController = jug ?? jugadorController;
                MatarJugadorYDestruir();
                return true;
            }

            if (!hit.collider.isTrigger)
            {
                if (mostrarLogsTrayecto)
                {
                    Debug.Log($"[ProyectilEnemigo] Destruido al chocar con: {hit.collider.name}");
                }
                transform.position = hit.point;
                yaImpacto = true;
                Destroy(gameObject);
                return true;
            }
        }

        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yaImpacto) return;

        if (other.GetComponentInParent<Torreta>() != null || other.CompareTag("ProyectilEnemigo"))
            return;

        JugadorController jug = other.GetComponentInParent<JugadorController>();
        if (jug != null || other.CompareTag("Player"))
        {
            jugadorController = jug ?? jugadorController;
            MatarJugadorYDestruir();
            return;
        }

        if (!other.isTrigger)
        {
            if (mostrarLogsTrayecto)
            {
                Debug.Log($"[ProyectilEnemigo] OnTriggerEnter destruido por: {other.name}");
            }
            yaImpacto = true;
            Destroy(gameObject);
        }
    }

    private void MatarJugadorYDestruir()
    {
        if (yaImpacto) return;
        yaImpacto = true;

        if (jugadorController == null)
        {
            jugadorController = FindFirstObjectByType<JugadorController>();
        }

        if (jugadorController != null)
        {
            jugadorController.Morir();
        }
        else if (GameManagerPuntos.Instancia != null)
        {
            GameManagerPuntos.Instancia.MostrarDerrota();
        }

        Destroy(gameObject);
    }
}