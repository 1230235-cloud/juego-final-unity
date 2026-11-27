using UnityEngine;
using UnityEngine.Events;

public class PlacaPresion : MonoBehaviour
{
    [Header("Conexión (Opcional para Q1)")]
    public PuertaControlada puertaVinculada;

    [Header("Feedback Visual")]
    public Color colorActivo = Color.green;
    public float hundimiento = 0.04f;

    [Header("Evento Extra (Para Acertijos Q4)")]
    public UnityEvent alPisarPlaca;

    private bool activada = false;
    private Vector3 posicionInicial;
    private Renderer rend;

    private void Awake()
    {
        posicionInicial = transform.localPosition;
        rend = GetComponent<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activada) return;

        if (other.TryGetComponent(out JugadorController _))
        {
            activada = true;
            transform.localPosition = posicionInicial + Vector3.down * hundimiento;

            if (rend != null)
            {
                rend.material.color = colorActivo;
            }

            if (puertaVinculada != null)
            {
                puertaVinculada.Abrir();
            }

            alPisarPlaca?.Invoke();
        }
    }
}