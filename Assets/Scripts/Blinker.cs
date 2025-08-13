using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
public class Blinker : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    // Parameters
    [Min(0f)]
    private float blinkLength = 0.2f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetOff();
    }
    private void SetOn()
    {
        spriteRenderer.enabled = true;
    }

    private void SetOff()
    {
        spriteRenderer.enabled = false;
    }

    public void Blink()
    {
        StartCoroutine(AnimateBlink());
    }

    private IEnumerator AnimateBlink()
    {
        float t = 0;
        SetOn();
        while (t < blinkLength)
        {
            t += Time.deltaTime;
            yield return null;
        }
        SetOff();
    }
}
