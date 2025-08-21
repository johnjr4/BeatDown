using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class PanelMenu : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Image panel;

    [SerializeField] private bool isOn;

    private void OnValidate()
    {
        if (background == null || panel == null) return;

        if (isOn) Show();
        else Hide();
    }

    public void SetDisplay(bool isOn)
    {
        this.isOn = isOn;
        background.gameObject.SetActive(isOn);
        panel.gameObject.SetActive(isOn);
    }

    public void Show()
    {
        SetDisplay(true);
    }

    public void Hide()
    {
        SetDisplay(false);
    }
}
