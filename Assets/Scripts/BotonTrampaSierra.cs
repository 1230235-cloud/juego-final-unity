using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BotonTrampaSierra : MonoBehaviour
{
    [Header("Configuración de la Sierra")]
    public GameObject prefabSierra;
    public Transform puntoAparicionSierra; // Lugar donde aparecerá la sierra (si lo dejas vacío, usa la posición del botón)
    public Vector3 offsetAparicion = new Vector3(0f, 0.3f, 0f);

    [Header("Comportamiento del Botón")]
    public bool activarUnaSolaVez = true;
    public float hundimientoBoton = 0.08f;

    private bool yaActivado = false;
    private Collider colBoton;

    private void Awake()
    {
        colBoton = GetComponent<Collider>();
        colBoton.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activarUnaSolaVez && yaActivado) return;

        JugadorController jugador = other.GetComponentInParent<JugadorController>();
        if (jugador == null) return;

        yaActivado = true;

        // Hunde visualmente el botón al pisarlo
        transform.position += Vector3.down * hundimientoBoton;

        if (prefabSierra == null) return;

        Vector3 posicionSpawn = puntoAparicionSierra != null
            ? puntoAparicionSierra.position + offsetAparicion
            : transform.position + offsetAparicion;

        Quaternion rotacionSpawn = puntoAparicionSierra != null
            ? puntoAparicionSierra.rotation
            : prefabSierra.transform.rotation;

        GameObject sierraInstanciada = Instantiate(prefabSierra, posicionSpawn, rotacionSpawn);
        sierraInstanciada.SetActive(true);
    }
}