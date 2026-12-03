
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class changeColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Configuração das Letras")]
    [SerializeField] private Transform letrasContainer;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hoverColor = Color.green;

    [Header("Tamanho")]
    private float tamanhoNormal = 1f;
    private float tamanhoHover = 1.075f;
    private float velocidade = 12f;

    private Image[] letterImages;
    private Vector3[] escalasOriginais;
    private Coroutine animacao;

    private void Awake()
    {
        if (letrasContainer == null)
            letrasContainer = transform.Find("letras");

        if (letrasContainer == null)
            letrasContainer = transform;

        letterImages = letrasContainer.GetComponentsInChildren<Image>();

        escalasOriginais = new Vector3[letterImages.Length];

        for (int i = 0; i < letterImages.Length; i++)
        {
            escalasOriginais[i] = letterImages[i].rectTransform.localScale;
        }
    }

    private void Start()
    {
        SetLettersColor(normalColor);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetLettersColor(hoverColor);
        Animar(tamanhoHover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetLettersColor(normalColor);
        Animar(tamanhoNormal);
    }

    private void SetLettersColor(Color color)
    {
        foreach (Image img in letterImages)
        {
            if (img != null)
                img.color = color;
        }
    }

    public void RestaurarCor()
    {
        SetLettersColor(normalColor);
        Animar(tamanhoNormal);
    }
    private void Animar(float multiplicador)
    {
        if (animacao != null)
            StopCoroutine(animacao);

        animacao = StartCoroutine(AnimarLetras(multiplicador));
    }

    private IEnumerator AnimarLetras(float multiplicador)
    {
        Vector3[] destinos = new Vector3[letterImages.Length];

        for (int i = 0; i < letterImages.Length; i++)
        {
            destinos[i] = escalasOriginais[i] * multiplicador;
        }

        bool terminou = false;

        while (!terminou)
        {
            terminou = true;

            for (int i = 0; i < letterImages.Length; i++)
            {
                if (letterImages[i] == null) continue;

                RectTransform rect = letterImages[i].rectTransform;

                rect.localScale = Vector3.Lerp(
                    rect.localScale,
                    destinos[i],
                    Time.deltaTime * velocidade
                );

                if (Vector3.Distance(rect.localScale, destinos[i]) > 0.001f)
                    terminou = false;
            }

            yield return null;
        }

        for (int i = 0; i < letterImages.Length; i++)
        {
            if (letterImages[i] != null)
                letterImages[i].rectTransform.localScale = destinos[i];
        }
    }
}
