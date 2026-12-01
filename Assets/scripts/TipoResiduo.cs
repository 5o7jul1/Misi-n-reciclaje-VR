using UnityEngine;

public enum TipoDeResiduo

/*{
    Aprovechables,
    NoAprovechables,
    Organicos
}

public class TipoResiduo : MonoBehaviour
{
    [Header("Configuración del residuo")]

    [Tooltip("Selecciona el tipo de basura de este objeto.")]
    public TipoDeResiduo tipoResiduo;
}

*/

    {
    Aprovechables,
    NoAprovechables,
    Organicos
    }

public class TipoResiduo : MonoBehaviour
{
    [Header("Configuración del residuo")]
    public TipoDeResiduo tipoResiduo;

    // Modified: guardar la posición original.
    private Transform padreInicial;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private Rigidbody rb;

    private void Awake()
    {
        // Modified: guardar los datos iniciales.
        padreInicial = transform.parent;
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;

        rb = GetComponent<Rigidbody>();
    }

    // Modified: restaurar el residuo al reiniciar.
    public void RestaurarPosicion()
    {
        transform.SetParent(padreInicial, false);
        transform.localPosition = posicionInicial;
        transform.localRotation = rotacionInicial;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}