
using UnityEngine;
using System.Collections;
using System;

public class tutorialLetters : MonoBehaviour
{   
    [NonSerialized] public GameObject move;
    [NonSerialized] public GameObject view;
    [NonSerialized] public GameObject jump;
    [NonSerialized] public GameObject checkpoint;
    [NonSerialized] public GameObject respawn;
    public Transform player;
    [NonSerialized] public GameObject CheckpointAtivador;
    [NonSerialized] public GameObject RespawnAtivador;
    [SerializeField] private DeviceAdapter adapter;

    [Header("PC")]
    [SerializeField] private GameObject ad;
    [SerializeField] private GameObject ws;
    [SerializeField] private GameObject space;
    [SerializeField] private GameObject c;
    [SerializeField] private GameObject r;
    [SerializeField] private GameObject pcCheckAct;
    [SerializeField] private GameObject pcRespAct;


    [Header("Mobile")]
    [SerializeField] private GameObject moveJoys;
    [SerializeField] private GameObject viewJoys;
    [SerializeField] private GameObject jumpButton;
    [SerializeField] private GameObject checkpointButton;
    [SerializeField] private GameObject respawnButton;
    [SerializeField] private GameObject mobCheckAct;
    [SerializeField] private GameObject mobRespAct;

    [Header("Movimentação")]
    public float posicaoInicialY = 330f;
    public float posicaoFinalY = 0f;
    public float velocidadeMovimento = 2f;
    public float alturaFinalSpace = 500f;

    [Header("Animação de escala")]
    public float escalaFinal = 0.7f;
    public float velocidadeEscala = 1f;

    [Header("Avançar tutorial")]
    public bool avancarAD;
    public bool avancarWS;
    public bool avancarSpace;
    public bool avancarCheckpoint;
    public bool avancarRespawn;

    [Header("Conclusão das etapas")]
    public bool concluiuAD;
    public bool concluiuWS;
    public bool concluiuSpace;
    public bool concluiuCheckpoint;
    public bool concluiuRespawn;

    private Vector3 escalaAD;
    private Vector3 escalaWS;
    private Vector3 escalaSpace;
    private Vector3 escalaCheckpoint;
    private Vector3 escalaRespawn;

    private bool podeAvancar = false;
    private bool spaceDesceu = false;
    private bool subindoSpace = false;

    private bool animarAD = false;
    private bool animarWS = false;
    private bool animarSpace = false;
    private bool animarCheckpoint = false;
    private bool animarRespawn = false;

    private float tempoAD = 0f;
    private float tempoWS = 0f;
    private float tempoSpace = 0f;
    private float tempoCheckpoint = 0f;
    private float tempoRespawn = 0f;

    void Start()
    {
        

        if(!adapter.isMobile)
        {
            move = ad;
            view = ws;
            jump = space;
            checkpoint = c;
            respawn = r;
            CheckpointAtivador = pcCheckAct;
            RespawnAtivador = pcRespAct;
        }
        else
        {
            move = moveJoys;
            view = viewJoys;
            jump = jumpButton;
            checkpoint = checkpointButton;
            respawn = respawnButton;
            CheckpointAtivador = mobCheckAct;
            RespawnAtivador = mobRespAct;
        }

        if (!GameManager.easyMode){
            CheckpointAtivador.SetActive(false);
            RespawnAtivador.SetActive(false);
        }

        escalaAD = move.transform.localScale;
        escalaWS = view.transform.localScale;
        escalaSpace = jump.transform.localScale;
        escalaCheckpoint = checkpoint.transform.localScale;
        escalaRespawn = respawn.transform.localScale;

        move.SetActive(true);
        view.SetActive(false);
        jump.SetActive(false);
        checkpoint.SetActive(false);
        respawn.SetActive(false);

        move.transform.localPosition = new Vector3(
            move.transform.localPosition.x,
            posicaoInicialY,
            move.transform.localPosition.z
        );

        view.transform.localPosition = new Vector3(
            view.transform.localPosition.x,
            posicaoInicialY,
            view.transform.localPosition.z
        );

        jump.transform.localPosition = new Vector3(
            jump.transform.localPosition.x,
            posicaoInicialY,
            jump.transform.localPosition.z
        );

        checkpoint.transform.localPosition = new Vector3(
            checkpoint.transform.localPosition.x,
            posicaoInicialY,
            checkpoint.transform.localPosition.z
        );

        respawn.transform.localPosition = new Vector3(
            respawn.transform.localPosition.x,
            posicaoInicialY,
            respawn.transform.localPosition.z
        );

        StartCoroutine(DescerObjeto(move));
        StartCoroutine(AnimarEscala());

        Debug.Log("Adapter: " + (adapter != null));
        Debug.Log("CheckpointAtivador: " + (CheckpointAtivador != null));
        Debug.Log("RespawnAtivador: " + (RespawnAtivador != null));
        Debug.Log("Player: " + (player != null));
    }

    void Update()
    {
        if (podeAvancar)
        {
            if (avancarAD && move.activeSelf && !concluiuAD)
            {
                avancarAD = false;
                podeAvancar = false;

                StartCoroutine(SubirObjeto(move, view));
            }

            if (avancarWS && view.activeSelf && concluiuAD && !concluiuWS)
            {
                avancarWS = false;
                podeAvancar = false;

                StartCoroutine(SubirObjeto(view, jump));
            }

            if (avancarCheckpoint && checkpoint.activeSelf && !concluiuCheckpoint)
            {
                avancarCheckpoint = false;
                podeAvancar = false;

                StartCoroutine(SubirObjeto(checkpoint, respawn));
            }
        }

        // Conclusão da etapa Space
        if (jump.activeSelf && spaceDesceu && !concluiuSpace
            && !subindoSpace && player != null
            && player.position.y > -4f)
        {
            StartCoroutine(SubirSpace());
        }

        // Conclusão da etapa Respawn
        if (avancarRespawn && respawn.activeSelf && !concluiuRespawn)
        {
            avancarRespawn = false;
            podeAvancar = false;

            StopCoroutine("TempoRespawn");

            StartCoroutine(SubirRespawn());
        }
    }

    IEnumerator AnimarEscala()
    {
        while (true)
        {
            if (animarAD)
            {
                tempoAD += Time.deltaTime * velocidadeEscala;

                float escala = Mathf.Lerp(
                    1f, escalaFinal,
                    Mathf.PingPong(tempoAD, 1f)
                );

                move.transform.localScale = escalaAD * escala;
            }

            if (animarWS)
            {
                tempoWS += Time.deltaTime * velocidadeEscala;

                float escala = Mathf.Lerp(
                    1f, escalaFinal,
                    Mathf.PingPong(tempoWS, 1f)
                );

                view.transform.localScale = escalaWS * escala;
            }

            if (animarSpace)
            {
                tempoSpace += Time.deltaTime * velocidadeEscala;

                float escala = Mathf.Lerp(
                    1f, escalaFinal,
                    Mathf.PingPong(tempoSpace, 1f)
                );

                jump.transform.localScale = escalaSpace * escala;
            }

            if (animarCheckpoint)
            {
                tempoCheckpoint += Time.deltaTime * velocidadeEscala;

                float escala = Mathf.Lerp(
                    1f, escalaFinal,
                    Mathf.PingPong(tempoCheckpoint, 1f)
                );

                checkpoint.transform.localScale = escalaCheckpoint * escala;
            }

            if (animarRespawn)
            {
                tempoRespawn += Time.deltaTime * velocidadeEscala;

                float escala = Mathf.Lerp(
                    1f, escalaFinal,
                    Mathf.PingPong(tempoRespawn, 1f)
                );

                respawn.transform.localScale = escalaRespawn * escala;
            }

            yield return null;
        }
    }

    IEnumerator DescerObjeto(GameObject objeto)
    {
        if (objeto == move) animarAD = false;
        if (objeto == view) animarWS = false;
        if (objeto == jump) animarSpace = false;
        if (objeto == checkpoint) animarCheckpoint = false;
        if (objeto == respawn) animarRespawn = false;

        while (!MoverObjeto(objeto))
        {
            yield return null;
        }

        if (objeto == move)
        {
            tempoAD = 0f;
            move.transform.localScale = escalaAD;
            animarAD = true;
            podeAvancar = true;
        }

        if (objeto == view)
        {
            tempoWS = 0f;
            view.transform.localScale = escalaWS;
            animarWS = true;
            podeAvancar = true;
        }

        if (objeto == jump)
        {
            tempoSpace = 0f;
            jump.transform.localScale = escalaSpace;
            animarSpace = true;
            spaceDesceu = true;
        }

        if (objeto == checkpoint && GameManager.easyMode)
        {
            tempoCheckpoint = 0f;
            checkpoint.transform.localScale = escalaCheckpoint;
            animarCheckpoint = true;
            podeAvancar = true;
        }

        if (objeto == respawn && GameManager.easyMode)
        {
            tempoRespawn = 0f;
            respawn.transform.localScale = escalaRespawn;
            animarRespawn = true;
            podeAvancar = true;

            StartCoroutine(TempoRespawn());
        }
    }

    bool MoverObjeto(GameObject objeto)
    {
        Vector3 posicao = objeto.transform.localPosition;

        posicao.y = Mathf.MoveTowards(
            posicao.y,
            posicaoFinalY,
            velocidadeMovimento * 100f * Time.deltaTime
        );

        objeto.transform.localPosition = posicao;

        return Mathf.Approximately(posicao.y, posicaoFinalY);
    }

    IEnumerator SubirObjeto(GameObject atual, GameObject proximo)
    {
        if (atual == move) animarAD = false;
        if (atual == view) animarWS = false;
        if (atual == checkpoint) animarCheckpoint = false;

        Vector3 posicao = atual.transform.localPosition;

        while (posicao.y < posicaoInicialY)
        {
            posicao.y = Mathf.MoveTowards(
                posicao.y,
                posicaoInicialY,
                velocidadeMovimento * 100f * Time.deltaTime
            );

            atual.transform.localPosition = posicao;

            yield return null;
        }

        atual.SetActive(false);

        if (atual == move) concluiuAD = true;
        if (atual == view) concluiuWS = true;
        if (atual == checkpoint) concluiuCheckpoint = true;

        Vector3 posicaoProximo = proximo.transform.localPosition;

        proximo.transform.localPosition = new Vector3(
            posicaoProximo.x,
            posicaoInicialY,
            posicaoProximo.z
        );

        if (proximo == move) move.transform.localScale = escalaWS;
        if (proximo == jump) jump.transform.localScale = escalaSpace;
        if (proximo == checkpoint) checkpoint.transform.localScale = escalaCheckpoint;
        if (proximo == respawn) respawn.transform.localScale = escalaRespawn;

        proximo.SetActive(true);

        yield return StartCoroutine(DescerObjeto(proximo));
    }

    IEnumerator SubirSpace()
    {
        subindoSpace = true;
        animarSpace = false;
        spaceDesceu = false;

        Vector3 posicao = jump.transform.localPosition;

        while (posicao.y < alturaFinalSpace)
        {
            posicao.y = Mathf.MoveTowards(
                posicao.y,
                alturaFinalSpace,
                velocidadeMovimento * 100f * Time.deltaTime
            );

            jump.transform.localPosition = posicao;

            yield return null;
        }

        jump.SetActive(false);
        concluiuSpace = true;

        checkpoint.transform.localPosition = new Vector3(
            checkpoint.transform.localPosition.x,
            posicaoInicialY,
            checkpoint.transform.localPosition.z
        );

        checkpoint.SetActive(true);

        yield return StartCoroutine(DescerObjeto(checkpoint));
    }

    IEnumerator TempoRespawn()
    {
        yield return new WaitForSeconds(5f);

        if (respawn.activeSelf && !concluiuRespawn)
        {
            avancarRespawn = true;
        }
    }

    IEnumerator SubirRespawn()
    {
        animarRespawn = false;

        Vector3 posicao = respawn.transform.localPosition;

        while (posicao.y < posicaoInicialY)
        {
            posicao.y = Mathf.MoveTowards(
                posicao.y,
                posicaoInicialY,
                velocidadeMovimento * 100f * Time.deltaTime
            );

            respawn.transform.localPosition = posicao;

            yield return null;
        }

        respawn.SetActive(false);
        concluiuRespawn = true;
        podeAvancar = false;
    }
}
