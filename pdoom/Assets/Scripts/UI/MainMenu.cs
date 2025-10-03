using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        // Play menu music
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic("MenuMusic");
        }
    }

    // Función para el botón Jugar
    public void PlayGame()
    {
        Debug.Log("Cargando nivel TestLevel...");
        SceneManager.LoadScene("TestLevel");
    }

    // Función para el botón Salir
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
