using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GeneradorMapa : MonoBehaviour
{
    [Header("Prefabs por Cuadrante (4 variantes cada uno)")]
    public GameObject[] variantesQ1;
    public GameObject[] variantesQ2;
    public GameObject[] variantesQ3;
    public GameObject[] variantesQ4;

    [Header("Ajuste de Separación (5x5 por cuadrante)")]
    public float tamanoCuadrante = 5f;

    [Header("Referencias de Juego")]
    public JugadorController jugador;
    public Key teclaRegenerar = Key.R;

    private readonly List<GameObject> instanciasActuales = new List<GameObject>();

    private void Start()
    {
        GenerarNuevoMapa();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[teclaRegenerar].wasPressedThisFrame)
        {
            GenerarNuevoMapa();
        }
    }

    public void GenerarNuevoMapa()
    {
        // 1. Limpiar variantes anteriores
        foreach (GameObject inst in instanciasActuales)
        {
            if (inst != null) Destroy(inst);
        }
        instanciasActuales.Clear();

        // 2. Reiniciar posición del jugador
        if (jugador != null)
        {
            jugador.ReiniciarPosicion();
        }

        float mitad = tamanoCuadrante * 0.5f;

        // 3. Instanciar las 4 zonas en sus coordenadas de cuadrante
        InstanciarAleatorio(variantesQ1, new Vector3(-mitad, 0f, mitad));
        InstanciarAleatorio(variantesQ2, new Vector3(mitad, 0f, mitad));
        InstanciarAleatorio(variantesQ3, new Vector3(-mitad, 0f, -mitad));
        InstanciarAleatorio(variantesQ4, new Vector3(mitad, 0f, -mitad));
    }

    private GameObject InstanciarAleatorio(GameObject[] pool, Vector3 posicion)
    {
        if (pool == null || pool.Length == 0) return null;

        int indice = Random.Range(0, pool.Length);
        if (pool[indice] == null) return null;

        GameObject clon = Instantiate(pool[indice], posicion, Quaternion.identity, transform);
        clon.SetActive(true);
        instanciasActuales.Add(clon);
        return clon;
    }
}