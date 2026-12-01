using UnityEngine;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Paneles del menú")]
    public GameObject panelMenu;
    public GameObject panelCreditos;

    [Header("GameManager")]
    public GameManager gameManager;

    // Inicia la partida
    public void IniciarJuego()
    {
        panelMenu.SetActive(false);
        panelCreditos.SetActive(false);

        if (gameManager != null)
        {
            gameManager.IniciarJuego();
        }
        else
        {
            Debug.LogWarning("Falta asignar el GameManager.");
        }
    }

    // Muestra los créditos
    public void MostrarCreditos()
    {
        panelMenu.SetActive(false);
        panelCreditos.SetActive(true);
    }

    // Regresa al menú principal
    public void VolverAlMenu()
    {
        panelCreditos.SetActive(false);
        panelMenu.SetActive(true);
    }

    // Cierra el videojuego
    public void Salir()
    {
        Application.Quit();

        Debug.Log("Para cerrar el juego en el Editor, detén la ejecución con el botón Play.");
    }
}
