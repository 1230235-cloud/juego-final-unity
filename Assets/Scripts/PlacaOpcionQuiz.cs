using System.Collections;
using UnityEngine;

public class PlacaOpcionQuiz : MonoBehaviour
{
    [Tooltip("0 = A, 1 = B, 2 = C")]
    [Range(0, 2)]
    public int indiceOpcion = 0;

    public Color colorNormal = Color.cyan;
    public Color colorCorrecto = Color.green;
    public Color colorIncorrecto = Color.red;

    private Renderer rend;
    private bool bloqueada = false;
    private bool jugadorEncima = false;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) rend.material.color = colorNormal;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (bloqueada || jugadorEncima) return;

        JugadorController jugador = other.GetComponentInParent<JugadorController>();
        if (jugador != null)
        {
            jugadorEncima = true;
            bloqueada = true;

            QuizManager qm = QuizManager.Instancia != null
                ? QuizManager.Instancia
                : FindFirstObjectByType<QuizManager>();

            if (qm != null)
            {
                qm.EvaluarRespuesta(indiceOpcion, this);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<JugadorController>() != null)
        {
            jugadorEncima = false;
        }
    }

    public void MarcarResultado(bool esCorrecta)
    {
        if (rend != null)
        {
            rend.material.color = esCorrecta ? colorCorrecto : colorIncorrecto;
        }

        // Si se equivocó, se resetea sola tras 0.8s para poder volver a intentar sin cambiar de pregunta
        if (!esCorrecta)
        {
            StopAllCoroutines();
            StartCoroutine(ResetearTrasError(0.8f));
        }
    }

    private IEnumerator ResetearTrasError(float espera)
    {
        yield return new WaitForSeconds(espera);
        ResetearPlaca();
    }

    public void ResetearPlaca()
    {
        StopAllCoroutines();
        bloqueada = false;
        jugadorEncima = false;
        if (rend != null) rend.material.color = colorNormal;
    }
}