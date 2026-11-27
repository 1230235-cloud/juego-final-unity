using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtaqueJugador : MonoBehaviour
{
    [Header("Ataque Frontal")]
    public float rangoAtaque = 2.2f;
    public float radioGolpe = 1.2f;
    public int danio = 1;
    public float enfriamiento = 0.5f;
    public GameObject efectoVisualAtaque; // Opcional: un cubo o malla que se active brevemente al golpear

    private float temporizador;
    private JugadorController jugadorController;

    private void Awake()
    {
        jugadorController = GetComponent<JugadorController>();
        if (efectoVisualAtaque != null) efectoVisualAtaque.SetActive(false);
    }

    private void Update()
    {
        if (temporizador > 0f)
            temporizador -= Time.deltaTime;

        if (jugadorController != null && !jugadorController.puedeMoverse)
            return;

        bool presionoAtacar = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            presionoAtacar = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            presionoAtacar = true;

        if (presionoAtacar && temporizador <= 0f)
        {
            EjecutarAtaque();
            temporizador = enfriamiento;
        }
    }

    private void EjecutarAtaque()
    {
        if (efectoVisualAtaque != null)
            StartCoroutine(MostrarEfecto());

        Vector3 centroGolpe = transform.position + transform.forward * (rangoAtaque * 0.6f) + Vector3.up * 0.8f;
        Collider[] impactos = Physics.OverlapSphere(centroGolpe, radioGolpe);

        foreach (Collider col in impactos)
        {
            EnemigoSalud enemigo = col.GetComponentInParent<EnemigoSalud>();
            if (enemigo != null)
            {
                enemigo.RecibirDanio(danio);
            }
        }
    }

    private IEnumerator MostrarEfecto()
    {
        efectoVisualAtaque.SetActive(true);
        yield return new WaitForSeconds(0.12f);
        efectoVisualAtaque.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 centroGolpe = transform.position + transform.forward * (rangoAtaque * 0.6f) + Vector3.up * 0.8f;
        Gizmos.DrawWireSphere(centroGolpe, radioGolpe);
    }
}