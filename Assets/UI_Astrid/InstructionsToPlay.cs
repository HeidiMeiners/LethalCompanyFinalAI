using UnityEngine;
using UnityEngine.SceneManagement;

public class InstructionsClickToPlay : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "SampleScene";
    [SerializeField] private float clickDelay = 0.2f;

    private float elapsedTime = 0f;
    private bool isTransitioning = false;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (isTransitioning) return;

        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= clickDelay && Input.GetMouseButtonDown(0))
        {
            isTransitioning = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}