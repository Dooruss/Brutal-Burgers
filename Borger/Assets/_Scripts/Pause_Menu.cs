using UnityEngine;

public class PauseResume : MonoBehaviour
{
    // The Dot is the cursor 
    [SerializeField] private GameObject PauseScreen;
    [SerializeField] private bool paused = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnPause();
        }
    }


    public void OnPause()
    {
        if (!paused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        // Pauses the game
        PauseScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        paused = true;
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        // Resume the game
        PauseScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        paused = false;
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        // Quits the game
        Application.Quit();
    }

    public void Retry()
    {
        // Reloads the current scene
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}