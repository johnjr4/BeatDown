using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Blinker : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    // Parameters
    [Min(0f)]
    [SerializeField]
    private float blinkLength = 0.2f;
    private TextMeshPro numberText;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        numberText = GetComponentInChildren<TextMeshPro>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetOff();
    }
    private void SetOn()
    {
        spriteRenderer.enabled = true;
        numberText.enabled = true;
    }

    private void SetOff()
    {
        spriteRenderer.enabled = false;
        numberText.enabled = false;
    }

    public void Blink()
    {
        numberText.text = "";
        StartCoroutine(AnimateBlink());
    }

    public void BlinkNum(int num)
    {
        numberText.text = num.ToString();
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
