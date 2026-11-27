using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Debug = UnityEngine.Debug;

[Serializable]
public class PreguntaEstudio
{
    public string enunciado;
    public string opcionA;
    public string opcionB;
    public string opcionC;
    [Range(0, 2)]
    public int indiceCorrecto; // 0 = A, 1 = B, 2 = C
}

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instancia { get; private set; }

    [Header("Referencias del Sistema")]
    public JugadorController jugador;
    public GeneradorMapa generadorMapa;

    [Header("1. Panel de Configuración (Al pisar placa inicial)")]
    public GameObject panelConfiguracion;
    public Slider sliderTiempo;               // Min: 5, Max: 60
    public TextMeshProUGUI textoTiempoSlider;
    public TMP_InputField inputTextoPreguntas; // Campo multilínea para pegar TXT
    public TMP_InputField inputMetaAciertos;  // Ej: 3 (límite de preguntas a acertar)
    public TextMeshProUGUI textoEstadoArchivo;

    [Header("2. Panel de Pregunta Activa (HUD)")]
    public GameObject panelQuizActivo;
    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI textoOpcionA;
    public TextMeshProUGUI textoOpcionB;
    public TextMeshProUGUI textoOpcionC;
    public TextMeshProUGUI textoScore;
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoTemporizador;
    public TextMeshProUGUI textoFeedback;

    [Header("3. Panel de Game Over (0 Vidas)")]
    public GameObject panelGameOver;

    [Header("Banco de Preguntas")]
    public List<PreguntaEstudio> bancoPreguntas = new List<PreguntaEstudio>();

    private List<PreguntaEstudio> colaPreguntas = new List<PreguntaEstudio>();
    private PreguntaEstudio preguntaActual;
    private PuertaControlada puertaActiva;
    private PlacaOpcionQuiz[] placasActivas;

    private float tiempoPorPregunta = 20f;
    private float tiempoRestante = 20f;
    private int vidas = 3;
    private int aciertos = 0;
    private int metaAciertos = 3;
    private bool desafioEnCurso = false;
    private bool esperandoTransicion = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (sliderTiempo != null)
        {
            sliderTiempo.minValue = 5f;
            sliderTiempo.maxValue = 60f;
            sliderTiempo.wholeNumbers = true;
            sliderTiempo.value = 20f;
            sliderTiempo.onValueChanged.AddListener(ActualizarTextoSlider);
            ActualizarTextoSlider(sliderTiempo.value);
        }

        OcultarTodosLosPaneles();
    }

    private void Update()
    {
        if (!desafioEnCurso || esperandoTransicion) return;

        tiempoRestante -= Time.deltaTime;
        if (textoTemporizador != null)
        {
            textoTemporizador.text = $"Tiempo: {Mathf.CeilToInt(Mathf.Max(0f, tiempoRestante))}s";
        }

        if (tiempoRestante <= 0f)
        {
            ProcesarFallo("¡Se acabó el tiempo!");
        }
    }

    private void ActualizarTextoSlider(float valor)
    {
        tiempoPorPregunta = valor;
        if (textoTiempoSlider != null)
        {
            textoTiempoSlider.text = $"Tiempo por pregunta: {Mathf.RoundToInt(valor)}s (Máx 60s)";
        }
    }

    public void AbrirConfiguracionQ4(PuertaControlada puerta, PlacaOpcionQuiz[] placas)
    {
        puertaActiva = puerta;
        placasActivas = placas;

        if (jugador != null) jugador.puedeMoverse = false;

        OcultarTodosLosPaneles();
        if (panelConfiguracion != null) panelConfiguracion.SetActive(true);
    }

    public void SeleccionarArchivoTxtDesdePC()
    {
        string ruta = AbrirDialogoArchivoLinux();
        if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
        {
            string contenido = File.ReadAllText(ruta);
            if (inputTextoPreguntas != null)
            {
                inputTextoPreguntas.text = contenido;
            }
            if (textoEstadoArchivo != null)
            {
                textoEstadoArchivo.text = $"Archivo cargado: {Path.GetFileName(ruta)}";
            }
        }
    }

    public void ConfirmarConfiguracionEIniciar()
    {
        CancelInvoke();

        if (sliderTiempo != null)
        {
            tiempoPorPregunta = Mathf.Clamp(sliderTiempo.value, 5f, 60f);
        }

        if (inputTextoPreguntas != null && !string.IsNullOrWhiteSpace(inputTextoPreguntas.text))
        {
            if (!IntentarCargarFormatoTxt(inputTextoPreguntas.text))
            {
                Debug.LogWarning("Formato TXT inválido. Usando preguntas por defecto.");
                CargarPreguntasPorDefecto();
            }
        }
        else if (bancoPreguntas.Count == 0)
        {
            CargarPreguntasPorDefecto();
        }

        if (inputMetaAciertos != null && int.TryParse(inputMetaAciertos.text, out int metaParseada) && metaParseada > 0)
        {
            metaAciertos = Mathf.Min(metaParseada, bancoPreguntas.Count);
        }
        else
        {
            metaAciertos = Mathf.Min(3, bancoPreguntas.Count);
        }

        vidas = 3;
        aciertos = 0;
        colaPreguntas = new List<PreguntaEstudio>(bancoPreguntas);

        OcultarTodosLosPaneles();
        if (panelQuizActivo != null) panelQuizActivo.SetActive(true);
        if (jugador != null) jugador.puedeMoverse = true;

        ActualizarHUD();
        CargarSiguientePregunta();
    }

    private void CargarSiguientePregunta()
    {
        esperandoTransicion = false;
        ResetearPlacasFisicas();

        if (colaPreguntas.Count == 0)
        {
            colaPreguntas = new List<PreguntaEstudio>(bancoPreguntas);
        }

        int idx = UnityEngine.Random.Range(0, colaPreguntas.Count);
        preguntaActual = colaPreguntas[idx];
        colaPreguntas.RemoveAt(idx);

        MostrarPreguntaActual();
    }

    private void ReintentarMismaPregunta()
    {
        esperandoTransicion = false;
        ResetearPlacasFisicas();
        MostrarPreguntaActual();
    }

    private void MostrarPreguntaActual()
    {
        if (preguntaActual == null) return;

        tiempoRestante = tiempoPorPregunta;
        desafioEnCurso = true;

        if (textoPregunta != null) textoPregunta.text = preguntaActual.enunciado;
        if (textoOpcionA != null) textoOpcionA.text = $"[A] {preguntaActual.opcionA}";
        if (textoOpcionB != null) textoOpcionB.text = $"[B] {preguntaActual.opcionB}";
        if (textoOpcionC != null) textoOpcionC.text = $"[C] {preguntaActual.opcionC}";
        if (textoFeedback != null) textoFeedback.text = "Pisa la placa A, B o C en el piso";
    }

    public void EvaluarRespuesta(int indiceElegido, PlacaOpcionQuiz placaPisada)
    {
        if (!desafioEnCurso || esperandoTransicion || preguntaActual == null) return;

        if (indiceElegido == preguntaActual.indiceCorrecto)
        {
            esperandoTransicion = true;
            aciertos++;
            if (placaPisada != null) placaPisada.MarcarResultado(true);
            ActualizarHUD();

            if (aciertos >= metaAciertos)
            {
                desafioEnCurso = false;
                ResetearPlacasFisicas();
                if (textoFeedback != null) textoFeedback.text = "¡Cuadrante completado! Compuerta abierta.";
                if (puertaActiva != null) puertaActiva.Abrir();
                Invoke(nameof(OcultarTodosLosPaneles), 1.5f);
            }
            else
            {
                if (textoFeedback != null) textoFeedback.text = "¡Correcto! Siguiente pregunta...";
                Invoke(nameof(CargarSiguientePregunta), 1.0f);
            }
        }
        else
        {
            if (placaPisada != null) placaPisada.MarcarResultado(false);
            ProcesarFallo("¡Respuesta incorrecta!");
        }
    }

    private void ProcesarFallo(string motivo)
    {
        esperandoTransicion = true;
        vidas--;
        ActualizarHUD();

        if (vidas <= 0)
        {
            desafioEnCurso = false;
            ResetearPlacasFisicas();
            if (jugador != null) jugador.puedeMoverse = false;
            OcultarTodosLosPaneles();
            if (panelGameOver != null) panelGameOver.SetActive(true);
        }
        else
        {
            if (textoFeedback != null) textoFeedback.text = $"{motivo} Intenta de nuevo ({vidas} vidas).";
            // Mantiene la misma pregunta en lugar de pasar a la siguiente
            Invoke(nameof(ReintentarMismaPregunta), 1.0f);
        }
    }

    public void ReiniciarJuegoCompletoDesdeCero()
    {
        CancelInvoke();
        desafioEnCurso = false;
        esperandoTransicion = false;
        ResetearPlacasFisicas();
        OcultarTodosLosPaneles();

        if (jugador != null) jugador.puedeMoverse = true;
        if (generadorMapa != null)
        {
            generadorMapa.GenerarNuevoMapa();
        }
    }

    private void ActualizarHUD()
    {
        if (textoScore != null) textoScore.text = $"Score: {aciertos} / {metaAciertos}";
        if (textoVidas != null) textoVidas.text = $"Vidas: {vidas} / 3";
    }

    private void ResetearPlacasFisicas()
    {
        if (placasActivas != null)
        {
            foreach (var p in placasActivas)
            {
                if (p != null) p.ResetearPlaca();
            }
        }

        // Respaldo: resetea cualquier placa activa en la variante instanciada
        PlacaOpcionQuiz[] todasLasPlacas = FindObjectsByType<PlacaOpcionQuiz>(FindObjectsSortMode.None);
        foreach (var p in todasLasPlacas)
        {
            if (p != null) p.ResetearPlaca();
        }
    }

    private void OcultarTodosLosPaneles()
    {
        if (panelConfiguracion != null) panelConfiguracion.SetActive(false);
        if (panelQuizActivo != null) panelQuizActivo.SetActive(false);
        if (panelGameOver != null) panelGameOver.SetActive(false);
    }

    private bool IntentarCargarFormatoTxt(string contenido)
    {
        List<PreguntaEstudio> cargadas = new List<PreguntaEstudio>();
        string[] lineas = contenido.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string linea in lineas)
        {
            if (linea.TrimStart().StartsWith("#")) continue;

            string[] partes = linea.Split('|');
            if (partes.Length < 5) continue;

            string resp = partes[4].Trim().ToUpper();
            int indice = 0;
            if (resp == "B" || resp == "1" || resp == "2") indice = (resp == "2") ? 2 : 1;
            else if (resp == "C") indice = 2;

            cargadas.Add(new PreguntaEstudio
            {
                enunciado = partes[0].Trim(),
                opcionA = partes[1].Trim(),
                opcionB = partes[2].Trim(),
                opcionC = partes[3].Trim(),
                indiceCorrecto = indice
            });
        }

        if (cargadas.Count > 0)
        {
            bancoPreguntas = cargadas;
            return true;
        }
        return false;
    }

    private void CargarPreguntasPorDefecto()
    {
        bancoPreguntas = new List<PreguntaEstudio>
        {
            new PreguntaEstudio { enunciado = "¿Qué protocolo opera sin conexión en transporte?", opcionA = "TCP", opcionB = "UDP", opcionC = "ICMP", indiceCorrecto = 1 },
            new PreguntaEstudio { enunciado = "¿Cuál es el puerto por defecto de SSH?", opcionA = "22", opcionB = "80", opcionC = "443", indiceCorrecto = 0 },
            new PreguntaEstudio { enunciado = "¿Qué comando lista permisos detallados en Linux?", opcionA = "ps aux", opcionB = "ls -la", opcionC = "df -h", indiceCorrecto = 1 },
            new PreguntaEstudio { enunciado = "¿Qué capa OSI maneja el enrutamiento IP?", opcionA = "Enlace", opcionB = "Red", opcionC = "Sesión", indiceCorrecto = 1 }
        };
    }

    private string AbrirDialogoArchivoLinux()
    {
        try
        {
            Process p = new Process();
            p.StartInfo.FileName = "zenity";
            p.StartInfo.Arguments = "--file-selection --title=\"Selecciona tu archivo TXT de preguntas\" --file-filter=\"*.txt\"";
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardOutput = true;
            p.Start();
            string salida = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit();
            return salida;
        }
        catch
        {
            Debug.LogWarning("Zenity no encontrado; pega el texto directamente en el recuadro.");
            return string.Empty;
        }
    }
}