using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string creditsSceneName = "Credits";

    // Guarda si vienes de "Victory" o de "WGameOver"
    public static string previousSceneName = "MainMenu";

    public void RetryOrReturnToGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Abre los créditos guardando la escena actual
    public void GoToCredits()
    {
        previousSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(creditsSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Cerrando aplicación...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}