using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectionColorFade : MonoBehaviour
{
    [Tooltip("Base color for selection; its alpha will be animated.")]
    public Color selectionColor = new Color(1f, 0.5f, 0f, 1f);

    [Tooltip("Time in seconds for a full fade-in→fade-out cycle (i.e. fade-in then fade-out takes 2 * fadeDuration seconds).")]
    public float fadeDuration = 1f;

    private Coroutine fadeCoroutine;
    private Renderer rndr;
    private MaterialPropertyBlock propertyBlock;

    void Awake()
    {
        rndr = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    void Start()
    {
        // Set initial color immediately
        SetColor(selectionColor);

        // Start the infinite fade coroutine
        fadeCoroutine = StartCoroutine(FadeAlphaLoop());
    }

    void OnValidate()
    {
        // In editor, update immediately
        if (rndr == null) rndr = GetComponent<Renderer>();
        if (propertyBlock == null) propertyBlock = new MaterialPropertyBlock();
        SetColor(selectionColor);
    }

    IEnumerator FadeAlphaLoop()
    {
        // Use Time.time inside loop to compute ping-pong alpha, so it remains smooth across pauses
        // Alternatively, could accumulate a local timer: float timer=0; then timer += Time.deltaTime; 
        // Here using Time.time yields simpler code.
        while (true)
        {
            // PingPong over [0, fadeDuration], period = 2*fadeDuration
            float alpha = Mathf.PingPong(Time.time, fadeDuration) / fadeDuration;
            Color c = selectionColor;
            c.a = alpha;
            SetColor(c);

            yield return null;
        }
    }

    void SetColor(Color color)
    {
        rndr.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_SelectionColor", color);
        rndr.SetPropertyBlock(propertyBlock);
    }

    void OnDestroy()
    {
        // Stop the coroutine if still running
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }
}
