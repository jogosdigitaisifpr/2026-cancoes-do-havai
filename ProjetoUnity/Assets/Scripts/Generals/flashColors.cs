using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class flashColors : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private AnimationCurve flashCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] float fadeInDuration;
    [SerializeField] float fadeOutDuration;
    [SerializeField] Color sucessColor;
    [SerializeField] Color failColor;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        originalColor = image.color;
    }

    public void CallFlash(bool sucess)
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        Color flashColor = sucess ? sucessColor : failColor;
        flashCoroutine = StartCoroutine(SmoothFlashRoutine(flashColor));
    }

    private IEnumerator SmoothFlashRoutine(Color flashColor)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = elapsedTime / fadeInDuration;
            
            float smoothProgress = flashCurve.Evaluate(normalizedTime);

            image.color = Color.Lerp(originalColor, flashColor, smoothProgress);
            yield return null;
        }

        elapsedTime = 0f;

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = elapsedTime / fadeOutDuration;
            
            float smoothProgress = flashCurve.Evaluate(normalizedTime);

            image.color = Color.Lerp(flashColor, originalColor, smoothProgress);
            yield return null;
        }

        image.color = originalColor;
        flashCoroutine = null;
    }
}
