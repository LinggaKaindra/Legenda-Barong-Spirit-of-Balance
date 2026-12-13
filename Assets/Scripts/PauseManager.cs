using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;

    private bool isPaused;
    private CursorLockMode previousCursorLockMode;
    private bool previousCursorVisible;

    public bool IsPaused => isPaused;

    private void Start()
    {
        if (pausePanel == null)
        {
            Debug.LogError("PauseManager: Pause Panel belum dihubungkan di Inspector.");
            return;
        }

        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || pausePanel == null)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        previousCursorLockMode = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Cursor.lockState = previousCursorLockMode;
        Cursor.visible = previousCursorVisible;
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Debug.Log("Keluar dari permainan.");
        Application.Quit();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}