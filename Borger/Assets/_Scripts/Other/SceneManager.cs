using UnityEngine;

public class SceneManager : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void SwitchScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
