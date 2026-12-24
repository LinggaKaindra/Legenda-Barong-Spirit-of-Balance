
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameBarong");
    }

    public void QuitGame()
    {
        Debug.Log("Keluar dari permainan.");
        Application.Quit();
    }
}
