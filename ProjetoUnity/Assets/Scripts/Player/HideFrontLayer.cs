using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class HideFrontLayer : MonoBehaviour
{
    [SerializeField] private Tilemap frontTilemap;
    [SerializeField] private LayerMask layerMask;
    [Range(0f, 1f)]
    [SerializeField] private float targetAlpha = 0.3f;
    [SerializeField] private float fadeSpeed = 4f;

    private Coroutine fadeCoroutine;

    void Start()
    {
        StartCoroutine(CheckFront());
    }
    IEnumerator CheckFront()
    {
        int layerMaskInt = layerMask.value;

        while (true)
        {
            bool hit = Physics2D.Raycast(transform.position, Vector2.one, .1f, layerMaskInt);
            float destinationAlpha = hit ? targetAlpha : 1.0f;

            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            if(destinationAlpha != frontTilemap.color.a)
            {
                fadeCoroutine = StartCoroutine(FadeTo(destinationAlpha));
            }

            yield return new WaitForSeconds(0.25f);
        }
    }

    IEnumerator FadeTo(float target)
    {
        Color currentColor = frontTilemap.color;

        while (!Mathf.Approximately(currentColor.a, target))
        {
            currentColor.a = Mathf.MoveTowards(currentColor.a, target, fadeSpeed * Time.deltaTime);
            frontTilemap.color = currentColor;
            yield return null;
        }

        currentColor.a = target;
        frontTilemap.color = currentColor;
    }
}
