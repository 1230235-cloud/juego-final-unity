using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuPrincipalManager : MonoBehaviour
{
    [Header("Paneles UI")]
    public GameObject panelMenuPrincipal;
    public GameObject hudJuego; // Opcional: si tienes texto de puntos en pantalla

    [Header("Referencias del Juego")]
    public JugadorController jugador;
    public GeneradorMapa generadorMapa;

    [Header("Botones del Menú")]
    public Button botonJugar;
    public Button botonNuevoMapa;
    public Button botonSalir;

    private void Start()
    {
        // Conectar eventos de botones automáticamente
        if (botonJugar != null) botonJugar.onClick.AddListener(IniciarJuego);
        if (botonNuevoMapa != null) botonNuevoMapa.onClick.AddListener(RegenerarYEntrar);
        if (botonSalir != null) botonSalir.onClick.AddListener(SalirDelJuego);

        MostrarMenu();
    }

    public void MostrarMenu()
    {
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
        if (hudJuego != null) hudJuego.SetActive(false);

        if (jugador != null)
        {
            jugador.puedeMoverse = false;
        }
    }

    public void IniciarJuego()
    {
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(false);
        if (hudJuego != null) hudJuego.SetActive(true);

        if (jugador != null)
        {
            jugador.puedeMoverse = true;
        }
    }

    public void RegenerarYEntrar()
    {
        if (generadorMapa != null)
        {
            generadorMapa.GenerarNuevoMapa();
        }
        IniciarJuego();
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}