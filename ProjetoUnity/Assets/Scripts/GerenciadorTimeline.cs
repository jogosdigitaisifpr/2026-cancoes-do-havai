using UnityEngine;
using UnityEngine.Playables;

public class GerenciadorTimeline : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private PlayableDirector _diretor;
    private RuntimeAnimatorController _controlador;
    private bool _consertado;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _diretor = GetComponent<PlayableDirector>();
    }

    private void OnEnable()
    {
        _controlador = animator.runtimeAnimatorController;
        animator.runtimeAnimatorController = null;
    }

    // Update is called once per frame
    void Update()
    {
        if(_diretor.state != PlayState.Playing && !_consertado)
        {
            animator.runtimeAnimatorController = _controlador;
            _consertado = true;
        }
    }
}
