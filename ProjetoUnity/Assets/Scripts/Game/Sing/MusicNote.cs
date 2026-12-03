using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MusicNote : MonoBehaviour
{
    public InputAction singAction;
    //public InputActionAsset inputActions;
    public SingManager singManager;
    public Vector2 direction;

    public float timeToCrossScreen = 5;
    public bool isMobile;
    public bool autoPlay = false;
    public bool miss;
    [SerializeField] float fadeInDuration = 1;
    [SerializeField] float hitMargin = .6f;
    [SerializeField] float missMargin = 2;
    [SerializeField] float despawnDistance = 5;
    [SerializeField] float startScale = 40;

    [SerializeField] public UnityEngine.UI.Image image;

    RectTransform rectTransform;
    public Vector2 targetPosition;

    float timeElapsed = 0;
    float fadeOutDuration;
    bool fadingOut;
    Vector2 startPosition;

    void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
        image.transform.localScale = Vector3.one;
        transform.localScale = Vector3.one * startScale;
        
        //singAction = inputActions.FindAction("Sing");

        if(!autoPlay)
        {
            singAction.performed += OnSing;
        }
        else if(!miss)
        {
            //fiz outras contas matematicas para chegar nesse tempo pra acertar a nota
            Invoke("PlayNote", timeToCrossScreen*transform.localPosition.y/(transform.localPosition.y - targetPosition.y));
        }
        StartCoroutine(FadeIn());
    }

    void OnDisable()
    {
        if(!autoPlay)
        {
            singAction.performed -= OnSing;
        }
    }

    void Update()
    {
        timeElapsed += Time.deltaTime;

        rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, timeElapsed/timeToCrossScreen);


        if(transform.localPosition.y <= 0 && !fadingOut)
        {
            fadeOutDuration = timeToCrossScreen - timeElapsed;
            StartCoroutine(FadeOut());
        }
        if(timeElapsed/timeToCrossScreen >= 1)
        {
            singManager.RecieveResult(rectTransform, false);
            gameObject.SetActive(false);
            Reset();
        }        
    }

    IEnumerator FadeIn()
    {
        float timeSinceSpawn = 0;
        Color imageColor = image.color;
        while(true)
        {
            timeSinceSpawn += Time.deltaTime;
            float alpha = timeSinceSpawn/fadeInDuration;
            imageColor.a = alpha;
            image.color = imageColor;
            if(alpha >= 1)
                break;
            yield return null;
        }
    }

    IEnumerator FadeOut()
    {
        float timeSince = 0;
        Color imageColor = image.color;
        while(true)
        {
            timeSince += Time.deltaTime;
            float scale = 1 - timeSince/fadeOutDuration;
            image.transform.localScale = Vector3.one * Mathf.Clamp01(scale);
            if(scale == 0)
                break;
            yield return null;
        }
    }

    public void PlayNote()
    {
        if(!gameObject.activeInHierarchy)
            return;
        float distance = Mathf.Abs(rectTransform.anchoredPosition.y);
        //print(distance);
        if(distance <= hitMargin)
        {
            //print(rectTransform.anchoredPosition + " " + distance);
            if(autoPlay)
            {
                singManager.RecieveResult(rectTransform, true, direction);
            }
            else
            {
                singManager.RecieveResult(rectTransform, true);
            }
        }else if(distance <= missMargin)
        {
            singManager.RecieveResult(rectTransform, false);
        }
        else
            return;


        gameObject.SetActive(false);
        Reset();
    }

    void Reset()
    {
        timeElapsed = 0;
    }

    private void OnSing(InputAction.CallbackContext value)
    {
       PlayNote();
    }
}
