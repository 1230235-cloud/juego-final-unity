using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    public JugadorController jugador;
    public Transform cuerpoJugador; // Si se deja vacío, usa el padre de esta cámara

    [Header("Sensibilidad y Límites")]
    public float sensibilidadX = 0.15f;
    public float sensibilidadY = 0.15f;
    public float limiteSuperior = 80f;
    public float limiteInferior = -80f;
    public bool bloquearCursorAlJugar = false;

    private float rotacionX = 0f;

    private void Start()
    {
        if (jugador == null)
            jugador = GetComponentInParent<JugadorController>();

        if (cuerpoJugador == null && jugador != null)
            cuerpoJugador = jugador.transform;
    }

    private void OnEnable()
    {
        ActualizarEstadoCursor();
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        bool puedeMirar = jugador == null || jugador.puedeMoverse;

        if (!puedeMirar)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (bloquearCursorAlJugar)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Mouse.current == null) return;

        Vector2 deltaMouse = Mouse.current.delta.ReadValue();
        float mouseX = deltaMouse.x * sensibilidadX;
        float mouseY = deltaMouse.y * sensibilidadY;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, limiteInferior, limiteSuperior);

        // Mirar arriba y abajo en la cámara
        transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);

        // Girar izquierda y derecha en el cuerpo del jugador
        if (cuerpoJugador != null)
        {
            cuerpoJugador.Rotate(Vector3.up * mouseX);
        }
    }

    private void ActualizarEstadoCursor()
    {
        bool puedeMirar = jugador != null && jugador.puedeMoverse;
        if (bloquearCursorAlJugar && puedeMirar)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}