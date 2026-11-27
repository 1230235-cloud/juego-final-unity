using UnityEngine;
using TMPro;

public class GameManagerPuntos : MonoBehaviour
{
    public static GameManagerPuntos Instancia { get; private set; }

    [Header("Configuración")]
    public int puntosParaGanar = 4;
    public JugadorController jugador;
    public GeneradorMapa generadorMapa;

    [Header("UI HUD (Siempre visible al jugar)")]
    public GameObject panelHudPuntos;
    public TextMeshProUGUI textoPuntosHUD;

    [Header("UI Pantalla de Victoria")]
    public GameObject panelVictoria;
    public TextMeshProUGUI textoResumenVictoria;

    [Header("UI Pantalla de Derrota")]
    public GameObject panelDerrota;

    private int puntosActuales = 0;
    private bool juegoTerminado = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
    }

    private void Start()
    {
        puntosActuales = 0;
        juegoTerminado = false;

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);

        ActualizarTextoHUD();
    }

    public void RegistrarPunto()
    {
        if (juegoTerminado) return;

        puntosActuales++;
        ActualizarTextoHUD();

        // Abre la puerta de salida del cuadrante correspondiente al punto obtenido (1, 2 o 3)
        AbrirPuertaPorCuadrante(puntosActuales);

        if (puntosActuales >= puntosParaGanar)
        {
            MostrarVictoria();
        }
    }

    private void ActualizarTextoHUD()
    {
        if (textoPuntosHUD != null)
        {
            textoPuntosHUD.text = $"Puntos: {puntosActuales} / {puntosParaGanar}";
        }
    }

    private void AbrirPuertaPorCuadrante(int numeroCuadrante)
    {
        PuertaCuadrante[] puertas = FindObjectsByType<PuertaCuadrante>(FindObjectsSortMode.None);
        foreach (PuertaCuadrante puerta in puertas)
        {
            if (puerta.idCuadrante == numeroCuadrante)
            {
                puerta.AbrirPuerta();
            }
        }
    }

    private void MostrarVictoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        if (jugador != null)
            jugador.puedeMoverse = false;

        if (panelHudPuntos != null)
            panelHudPuntos.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);

        if (textoResumenVictoria != null)
            textoResumenVictoria.text = $"¡Recolectaste los {puntosActuales} puntos!";

        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }

    public void MostrarDerrota()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        if (jugador != null)
            jugador.puedeMoverse = false;

        if (panelHudPuntos != null)
            panelHudPuntos.SetActive(false);

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(true);
    }

    public void ReiniciarPartidaCompleta()
    {
        puntosActuales = 0;
        juegoTerminado = false;

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);

        if (panelHudPuntos != null)
            panelHudPuntos.SetActive(true);

        ActualizarTextoHUD();

        if (generadorMapa != null)
            generadorMapa.GenerarNuevoMapa();

        if (jugador != null)
        {
            jugador.ReiniciarEstadisticas();
            jugador.puedeMoverse = true;
        }
    }
}