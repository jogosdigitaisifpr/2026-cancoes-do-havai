using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RespawnQuick : MonoBehaviour
{
    InputAction respawn;
    [SerializeField] float timeToRespawn = 2;
    [SerializeField] float timeToChangePosition = .75f;
    [SerializeField] float respawnDelay = 2;
    [SerializeField] float respawnForce = 8;
    [SerializeField] GameObject spawn;
    [SerializeField] ParticleSystem featherParticles;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Movement movement;
    [SerializeField] InputActionAsset inputActions;

    
    Coroutine coroutine;
    float timer;
    bool coroutineInPlay;
    Color spriteColor;
    Animator eggAnimator;

    EventInstance gameOverSFX;
    EventInstance respawnSFX;

    void Awake()
    {
        respawn = inputActions.FindAction("Respawn");

        respawn.performed += StartRespawn;
        respawn.canceled += CancelRespawn;
    }

    void Start()
    {
        gameOverSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.gameOver);
        respawnSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.respawn);

        eggAnimator = spawn.GetComponent<Animator>();
        spriteColor = spriteRenderer.color;
        if(!GameManager.easyMode)
        {
            respawn.performed -= StartRespawn;
            respawn.canceled -= CancelRespawn;
            this.enabled = false;
        }
    }

    void OnDestroy()
    {
        respawn.performed -= StartRespawn;
        respawn.canceled -= CancelRespawn;
    }

    IEnumerator RespawnTimer()
    {
        coroutineInPlay = true;
        while(true)
        {
            timer += Time.deltaTime;
            if(timer >= timeToRespawn)
            {
                Die();
                break;
            }

            yield return null;
        }
        coroutineInPlay = false;
    }
    void Die()
    {
        gameOverSFX.start();
        movement.disableMovement = true;
        featherParticles.Play();
        spriteColor.a = 0;
        spriteRenderer.color = spriteColor;
        Invoke("Respawn", respawnDelay);
        Invoke("ChangePosition", timeToChangePosition);
    }

    void ChangePosition()
    {
        eggAnimator.SetTrigger("Hatch");
        transform.position = spawn.transform.position;
    }
    void Respawn()
    {
        respawnSFX.start();
        spriteColor.a = 1;
        spriteRenderer.color = spriteColor;
        rb.AddForce(Vector2.up * respawnForce, ForceMode2D.Impulse);
        movement.disableMovement = false;
    }

    void StartRespawn(InputAction.CallbackContext value)
    {
        if(!coroutineInPlay)
            coroutine = StartCoroutine(RespawnTimer());
    }

    void CancelRespawn(InputAction.CallbackContext value)
    {
        if(coroutineInPlay)
            StopCoroutine(coroutine);
        timer = 0;
        coroutineInPlay = false;
    }
}
