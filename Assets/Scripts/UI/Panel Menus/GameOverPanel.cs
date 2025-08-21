using UnityEngine;

public class GameOverPanel : PanelMenu
{
    private void OnEnable()
    {
        GameManager.OnGameOver += Show;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= Show;
    }
}
