using System.Collections;
using UnityEngine;

public class SierraLetal : MonoBehaviour
{
    [Header("Rotación de la Sierra")]
    public Vector3 ejesRotacion = new Vector3(0f, 0f, -720f); // Grados por segundo

    [Header("Ocultar y Desactivar")]
    public float duracionActiva = 2f; // Tiempo en segundos antes de ocultarse y desactivarse
    public bool destruirAlOcultar = false; // Déjalo en false para solo ocultar/desactivar
    public float radioTriggerRespaldo = 0.5f;

    private Collider col;
    private Coroutine rutinaDuracion;

    private void Awake()
    {
        col = GetComponent<Collider>();

        if (col == null)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = radioTriggerRespaldo;
            sphere.isTrigger = true;
            col = sphere;
        }
        else if (col is MeshCollider meshCol)
        {
            // Evita lanzar excepción si el MeshCollider es cóncavo
            if (meshCol.sharedMesh != null && meshCol.convex)
            {
                meshCol.isTrigger = true;
            }
            else
            {
                SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
                sphere.radius = radioTriggerRespaldo;
                sphere.isTrigger = true;
                col = sphere;
            }
        }
        else
        {
            col.isTrigger = true;
        }
    }

    private void OnEnable()
    {
        if (col != null)
            col.enabled = true;

        if (rutinaDuracion != null)
            StopCoroutine(rutinaDuracion);

        if (duracionActiva > 0f)
            rutinaDuracion = StartCoroutine(DesactivarTrasTiempo());
    }

    private void Update()
    {
        if (!gameObject.activeInHierarchy) return;

        transform.Rotate(ejesRotacion * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (col != null && !col.enabled) return;

        JugadorController jugador = other.GetComponentInParent<JugadorController>();
        if (jugador != null)
        {
            jugador.Morir();
            OcultarYDesactivar();
        }
    }

    private IEnumerator DesactivarTrasTiempo()
    {
        yield return new WaitForSeconds(duracionActiva);
        OcultarYDesactivar();
    }

    public void OcultarYDesactivar()
    {
        if (rutinaDuracion != null)
        {
            StopCoroutine(rutinaDuracion);
            rutinaDuracion = null;
        }

        if (col != null)
            col.enabled = false;

        if (destruirAlOcultar)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}