using System.Collections.Generic;
using UnityEngine;

public class ClasificadorCaneca : MonoBehaviour
{
    [Header("Configuración de la caneca")]

    public TipoDeResiduo tipoAceptado;


    [Header("Audio de Acierto")]
    public AudioClip sonidoAcierto; // Arrastra aquí tu sonido de acierto desde Unity
    private AudioSource audioSourceCaneca;

    // Evita repetir el mensaje mientras el mismo residuo
    // permanece dentro de la zona de detección.
    private HashSet<TipoResiduo> residuosDetectados =
        new HashSet<TipoResiduo>();

    private void Awake()
    {
        Collider zona = GetComponent<Collider>();

        if (zona == null)
        {
            Debug.LogError(
                "La zona de la caneca necesita un Collider.",
                this
            );
            return;
        }

        if (!zona.isTrigger)
        {
            Debug.LogWarning(
                "El Collider de la caneca debe tener activado Is Trigger.",
                this
            );
        }

        audioSourceCaneca = GetComponent<AudioSource>();
        if (audioSourceCaneca == null)
        {
            audioSourceCaneca = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Busca el componente en el objeto que entra o en alguno de sus objetos padre.
        TipoResiduo residuo =
            other.GetComponentInParent<TipoResiduo>();

        // Si no es un objeto de basura configurado, no se realiza ninguna clasificación.
        if (residuo == null)
        {
            return;
        }

        // Evita mostrar varias veces el mismo resultado mientras el residuo permanece en la caneca.
        if (!residuosDetectados.Add(residuo))
        {
            return;
        }

        // Compara el tipo de residuo con el tipo aceptado.
        if (residuo.tipoResiduo == tipoAceptado)
        {
            Debug.Log(
                "CLASIFICACIÓN CORRECTA: " +
                residuo.tipoResiduo +
                " en la caneca de " + tipoAceptado + ".",
                residuo
            );

            // Reproducir sonido de acierto de forma limpia con PlayOneShot
            if (sonidoAcierto != null && audioSourceCaneca != null)
            {
                audioSourceCaneca.PlayOneShot(sonidoAcierto);
            }

            // Modified: registrar la clasificación correcta en el GameManager.
            GameManager manager = FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                manager.RegistrarResiduoCorrecto(residuo);
            }
        }
        else
        {
            Debug.LogWarning(
                "CLASIFICACIÓN INCORRECTA: el residuo es " +
                residuo.tipoResiduo +
                ", pero esta caneca acepta " +
                tipoAceptado + ".",
                residuo
            );
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Permite volver a evaluar el residuo si sale
        // de la zona y entra nuevamente.
        TipoResiduo residuo =
            other.GetComponentInParent<TipoResiduo>();

        if (residuo != null)
        {
            residuosDetectados.Remove(residuo);
        }
    }
    public void ReiniciarClasificador()
    {
        residuosDetectados.Clear();
    }
}