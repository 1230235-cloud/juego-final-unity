using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class JugadorController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float gravedad = -9.81f;

    [Header("Estado y Progreso")]
    public bool puedeMoverse = false;
    public int puntos = 0;

    private CharacterController controller;
    private Animator anim;
    private float velocidadVertical;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private bool estaMuerto = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    private void Update()
    {
        if (!puedeMoverse || estaMuerto)
        {
            if (anim != null)
            {
                anim.SetBool("Caminando", false);
            }
            AplicarGravedad();
            return;
        }

        Vector2 input = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
        }

        // Movimiento relativo a la orientación actual del jugador en primera persona
        Vector3 direccion = (transform.right * input.x + transform.forward * input.y).normalized;
        bool seMueve = direccion.sqrMagnitude > 0.01f;

        if (seMueve)
        {
            controller.Move(direccion * velocidad * Time.deltaTime);
        }

        AplicarGravedad();

        if (anim != null)
        {
            anim.SetBool("Caminando", seMueve);
        }
    }

    private void AplicarGravedad()
    {
        if (controller.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        velocidadVertical += gravedad * Time.deltaTime;
        controller.Move(new Vector3(0f, velocidadVertical, 0f) * Time.deltaTime);
    }

    public void SumarPunto()
    {
        puntos++;
    }

    public void ReiniciarPosicion()
    {
        if (controller != null) controller.enabled = false;
        transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
        velocidadVertical = 0f;
        if (controller != null) controller.enabled = true;
    }

    public void ReiniciarEstadisticas()
    {
        puntos = 0;
        estaMuerto = false;
        puedeMoverse = true;
        ReiniciarPosicion();

        if (anim != null)
        {
            anim.SetBool("Caminando", false);
        }
    }

    public void Morir()
    {
        if (estaMuerto) return;
        estaMuerto = true;
        puedeMoverse = false;

        if (anim != null)
        {
            anim.SetBool("Caminando", false);
        }

        if (GameManagerPuntos.Instancia != null)
        {
            GameManagerPuntos.Instancia.MostrarDerrota();
        }
    }

    // Detecta enemigos o proyectiles con Is Trigger activado
    private void OnTriggerEnter(Collider other)
    {
        if (estaMuerto) return;

        if (other.CompareTag("Enemigo") || other.CompareTag("ProyectilEnemigo"))
        {
            Morir();
        }
    }

    // Detecta enemigos con Collider sólido (sin Is Trigger)
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (estaMuerto) return;

        if (hit.gameObject.CompareTag("Enemigo"))
        {
            Morir();
        }
    }
}