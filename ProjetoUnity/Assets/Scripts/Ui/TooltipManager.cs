using System.Collections;
using TMPro;
using UnityEngine;

public class TooltipManager : MonoBehaviour
{
    [SerializeField] float targetYPos = -112;
    [SerializeField] float durationPerWord = 1;
    [SerializeField] float timeToAppear = 1;
    [SerializeField] float timeToGoBack = 2;
    [SerializeField] TMP_Text tooltip;
    [SerializeField] RectTransform tooltipTransform;
    Vector2 startPos;


    public void SpawnTooltip(string tooltipText)
    {
        tooltipTransform.anchoredPosition = startPos;
        tooltip.text = tooltipText;
        
        char[] delimiters = new char[] {' ', '\r', '\n' };
        int numberOfWords = tooltipText.Split(delimiters, System.StringSplitOptions.RemoveEmptyEntries).Length; 
        StopAllCoroutines();
        CancelInvoke();
        StartCoroutine(PositionSelf(new Vector2(tooltipTransform.anchoredPosition.x, targetYPos), timeToAppear));
        Invoke("GoBack", 5 + durationPerWord*numberOfWords);
    }

    void GoBack()
    {
        StartCoroutine(PositionSelf(startPos, timeToGoBack));
        Invoke("ClearText", timeToGoBack);
    }

    void ClearText()
    {
        tooltip.text = "";
    }

    void Start()
    {
        startPos = tooltipTransform.anchoredPosition;
    }

    
    IEnumerator PositionSelf(Vector2 target, float targetTime)
    {
        Vector2 positionOnStart = tooltipTransform.anchoredPosition;
        float timeElapsed = 0;
        while (tooltipTransform.anchoredPosition != target)
        {
            timeElapsed += Time.deltaTime;
            tooltipTransform.anchoredPosition = Vector3.Slerp(positionOnStart, target, timeElapsed/targetTime);
            yield return null;
        }
    }
}
