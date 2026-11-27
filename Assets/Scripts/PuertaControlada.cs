using UnityEngine;

public class PuertaControlada : MonoBehaviour
{
    public float desplazamientoBajada = 1.2f;
    public float velocidad = 4f;
    public bool permanecerAbierta = true;

    private Vector3 posCerrada;
    private Vector3 posAbierta;
    private bool estaAbierta = false;

    private void Awake()
    {
        posCerrada = transform.position;
        posAbierta = posCerrada + Vector3.down * desplazamientoBajada;
    }

    private void Update()
    {
        Vector3 objetivo = estaAbierta ? posAbierta : posCerrada;
        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);
    }

    public void Abrir()
    {
        estaAbierta = true;
    }

    public void Cerrar()
    {
        if (permanecerAbierta) return;
        estaAbierta = false;
    }
}