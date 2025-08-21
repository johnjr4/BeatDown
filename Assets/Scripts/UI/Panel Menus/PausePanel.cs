using UnityEngine;

public class PausePanel : PanelMenu
{
    private void OnEnable()
    {
        GameManager.OnPauseToggle += SetDisplay;
    }

    private void OnDisable()
    {
        GameManager.OnPauseToggle -= SetDisplay;
    }
}
