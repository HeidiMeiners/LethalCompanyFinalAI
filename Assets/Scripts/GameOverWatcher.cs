using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverWatcher : MonoBehaviour
{
    [SerializeField] private string gameOverSceneName = "WGameOver";
    private bool triggered = false;

    private void Update()
    {
        if (!triggered && Global.personajeMuerto)
        {
            triggered = true;
            Global.personajeMuerto = false;
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}