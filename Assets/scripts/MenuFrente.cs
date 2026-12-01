using UnityEngine;

public class MenuFrente : MonoBehaviour
{
    public Transform camaraJugador;
    public float distancia = 2f;
    public float altura = 0f;

    void Start()
    {
        MostrarFrenteJugador();
    }

    public void MostrarFrenteJugador()
    {
        if (camaraJugador == null)
        {
            Debug.LogWarning("Falta asignar la cámara del jugador.");
            return;
        }

        // Obtener la dirección horizontal hacia donde mira el jugador.
        Vector3 adelante = Vector3.ProjectOnPlane(
            camaraJugador.forward, Vector3.up
        ).normalized;

        if (adelante.sqrMagnitude < 0.001f)
            return;

        // Colocar el menú frente al jugador.
        transform.position = camaraJugador.position
            + adelante * distancia
            + Vector3.up * altura;

        // Mantener el menú derecho y orientado hacia el jugador.
        transform.rotation = Quaternion.LookRotation(
    adelante, Vector3.up
        );
    }
}
