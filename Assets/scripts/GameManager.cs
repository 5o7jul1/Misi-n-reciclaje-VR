using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class GameManager : MonoBehaviour
{
    [Header("Configuración del juego")]
    public float tiempoInicial = 120f;
    public int residuosNecesarios = 6;

    [Header("Textos de la interfaz")]
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoResiduos;

    [Header("Pantallas finales")]
    public GameObject pantallaGanar;
    public GameObject pantallaGameOver;

    // Modified: referencia al jugador XR.
    [Header("Jugador")]
    public Transform jugadorXR;

    [Header("Sonido")]
    public AudioSource audioAmbiente;

    private float tiempoRestante;
    private int residuosClasificados;
    private bool juegoActivo = false;

    private HashSet<TipoResiduo> residuosContados =
        new HashSet<TipoResiduo>();

    // Modified: guardar residuos y canecas de la escena.
    private TipoResiduo[] todosLosResiduos;
    private ClasificadorCaneca[] todasLasCanecas;

    // Modified: guardar la posición inicial del jugador.
    private Vector3 posicionInicialJugador;
    private Quaternion rotacionInicialJugador;
    public Transform puntoInicio;

    private void Start()
    {
        // Modified: registrar los residuos y canecas.
        todosLosResiduos = FindObjectsByType<TipoResiduo>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        todasLasCanecas = FindObjectsByType<ClasificadorCaneca>(
            FindObjectsSortMode.None
        );

        // Modified: guardar la posición inicial del jugador.
        if (jugadorXR != null)
        {
            posicionInicialJugador = jugadorXR.position;
            rotacionInicialJugador = jugadorXR.rotation;
        }
        else
        {
            Debug.LogWarning(
                "Asigna XR Origin en el campo Jugador XR del GameManager."
            );
        }

        tiempoRestante = tiempoInicial;
        residuosClasificados = 0;
        residuosContados.Clear();

        // Esperar hasta pulsar Iniciar juego.
        juegoActivo = false;

        if (pantallaGanar != null)
            pantallaGanar.SetActive(false);

        if (pantallaGameOver != null)
            pantallaGameOver.SetActive(false);

        ActualizarInterfaz();
    }

    private void Update()
    {
        if (!juegoActivo)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            juegoActivo = false;

            if (residuosClasificados < residuosNecesarios)
            {
                if (pantallaGameOver != null)
                {
                    pantallaGameOver.SetActive(true);

                    // Colocar el menú frente al jugador.
                    MenuFrente menu =
                        pantallaGameOver.GetComponentInParent<MenuFrente>();

                    if (menu != null)
                    {
                        menu.MostrarFrenteJugador();
                    }
                    else
                    {
                        Debug.LogWarning(
                            "No se encontró MenuFrente en el Canvas."
                        );
                    }
                }
            }
        }

        ActualizarInterfaz();
    }

    public void IniciarJuego()
    {
        // Modified: restaurar el escenario antes de empezar.
        RestaurarEscenario();

        tiempoRestante = tiempoInicial;
        residuosClasificados = 0;
        residuosContados.Clear();

        juegoActivo = true;

        // Reproducir sonido ambiente al iniciar
        if (audioAmbiente != null && !audioAmbiente.isPlaying)
        {
            audioAmbiente.Play();
        }

        if (pantallaGanar != null)
            pantallaGanar.SetActive(false);

        if (pantallaGameOver != null)
            pantallaGameOver.SetActive(false);

        ActualizarInterfaz();
    }

    public void RegistrarResiduoCorrecto(TipoResiduo residuo)
    {
        if (!juegoActivo || residuo == null)
            return;

        // Cada objeto solo puede contar una vez.
        if (!residuosContados.Add(residuo))
            return;

        residuosClasificados++;

        ActualizarInterfaz();

        if (residuosClasificados >= residuosNecesarios)
        {
            juegoActivo = false;

            if (pantallaGanar != null)
            {
                pantallaGanar.SetActive(true);

                // Colocar el menú de victoria frente al jugador.
                MenuFrente menu =
                    pantallaGanar.GetComponentInParent<MenuFrente>();

                if (menu != null)
                {
                    menu.MostrarFrenteJugador();
                }
                else
                {
                    Debug.LogWarning(
                        "No se encontró MenuFrenteJugador en el Canvas de victoria."
                    );
                }
            }
        }
    }

    // Modified: restaurar los residuos, canecas y jugador.
    private void RestaurarEscenario()
    {


        if (todosLosResiduos != null)
        {
            foreach (TipoResiduo residuo in todosLosResiduos)
            {
                if (residuo != null)
                    residuo.RestaurarPosicion();
            }
        }

        if (todasLasCanecas != null)
        {
            foreach (ClasificadorCaneca caneca in todasLasCanecas)
            {
                if (caneca != null)
                    caneca.ReiniciarClasificador();
            }
        }

        if (jugadorXR != null && puntoInicio != null)
        {
            // Usar el TeleportationProvider limpio sin propiedades obsoletas o conflictivas
            TeleportationProvider teleportProvider = FindFirstObjectByType<TeleportationProvider>();

            if (teleportProvider != null)
            {
                TeleportRequest request = new TeleportRequest()
                {
                    destinationPosition = puntoInicio.position,
                    destinationRotation = puntoInicio.rotation
                };

                teleportProvider.QueueTeleportRequest(request);
            }
            else
            {
                // Respaldo de seguridad si no hay proveedor en la escena
                CharacterController controlador = jugadorXR.GetComponent<CharacterController>();
                if (controlador != null) controlador.enabled = false;

                jugadorXR.SetPositionAndRotation(puntoInicio.position, puntoInicio.rotation);
                Physics.SyncTransforms();

                if (controlador != null) controlador.enabled = true;
            }
        }
        else
        {
            Debug.LogError("El Jugador XR o el Punto de Inicio no están asignados en el GameManager.");
        }
    }



    public void ReiniciarJuego()
    {
        IniciarJuego();
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }

    private void ActualizarInterfaz()
    {
        if (textoTiempo != null)
        {
            int segundos = Mathf.CeilToInt(tiempoRestante);
            int minutos = segundos / 60;
            segundos = segundos % 60;

            textoTiempo.text =
                minutos.ToString("00") +
                ":" + segundos.ToString("00");
        }

        if (textoResiduos != null)
        {
            textoResiduos.text =
                residuosClasificados +
                " / " + residuosNecesarios;
        }
    }
}