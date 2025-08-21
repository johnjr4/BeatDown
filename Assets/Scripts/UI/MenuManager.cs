using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(SceneNames.gameplay);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
