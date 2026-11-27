using UnityEngine;

public class PlacaInicioQuiz : MonoBehaviour
{
    [Header("Referencias del Prefab Q4")]
    public PuertaControlada puertaQ4;
    public PlacaOpcionQuiz[] placasOpciones; // Las 3 placas A, B, C

    [Header("Visual")]
    public Color colorInicial = Color.yellow;
    public Color colorActivada = Color.gray;

    private bool yaIniciado = false;
    private Renderer rend;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) rend.material.color = colorInicial;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yaIniciado) return;

        if (other.TryGetComponent(out JugadorController _))
        {
            yaIniciado = true;
            if (rend != null) rend.material.color = colorActivada;

            if (QuizManager.Instancia != null)
            {
                QuizManager.Instancia.AbrirConfiguracionQ4(puertaQ4, placasOpciones);
            }
        }
    }
}