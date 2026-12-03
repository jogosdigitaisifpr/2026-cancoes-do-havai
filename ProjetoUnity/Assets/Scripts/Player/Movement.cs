using NUnit.Framework;
//using Unity.Android.Gradle.Manifest;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using FMOD.Studio;
using FMODUnity;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{
    InputAction jump;
    InputAction move;

    [SerializeField] LayerMask groundLayer;
    [SerializeField] float speed = 5f;
    [SerializeField] float acceleration = 50f;
    [SerializeField] float[] jumpForce = {7, 13, 10, 7, 4};
    [SerializeField] float jumpAngle = 80;
    [SerializeField] float jumpDelay = 0.2f;
    [SerializeField] float moveDelay = 0.1f;
    [SerializeField] int maxJumps = 4;
    [SerializeField] float jumpCheckRadius = 0.3f;
    [SerializeField] float jumpCheckOffset = 0.7f;
    [SerializeField] float glideAcceleration = 20f;
    [SerializeField] float glidingSpeed = 10f;
    [SerializeField] bool isGrounded = false;
    public bool disableMovement;
    float startGravity;
    float delayTimer;
    bool canMoveJump = true;
    int jumpsLeft;
    bool jumping;
    bool gliding;
    
    Vector2 moveDir;

    [SerializeField] Rigidbody2D rb;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator animator;
    [SerializeField] InputActionAsset inputActions;

    // Audio
    EventInstance footstepsSFX;
    EventInstance flySFX;
    EventInstance glideSFX;
    EventInstance vegetationSFX; // Talvez não seria bom isso estar aqui e sim em outro script, mas fazer o que

    void Awake()
    {
        startGravity = rb.gravityScale;

        jump = inputActions.FindAction("Jump");
        move = inputActions.FindAction("Move");

        jump.performed += Jump;
        jump.canceled += StopGlide;
        move.performed += OnMove;
        move.canceled += OnMove;
        jumpsLeft = maxJumps;
    }

    void OnDestroy()
    {

        jump.performed -= Jump;
        jump.canceled -= StopGlide;
        move.performed -= OnMove;
        move.canceled -= OnMove;
        jumpsLeft = maxJumps;
    }

    private void Start()
    {
        footstepsSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.footsteps);
        footstepsSFX.setParameterByName(AudioManager.Instance.Events.isSmall, 1);
        footstepsSFX.setParameterByName(AudioManager.Instance.Events.is2d, 1);
        footstepsSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));

        flySFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.fly);
        flySFX.setParameterByName(AudioManager.Instance.Events.is2d, 1);

        glideSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.glide);

        vegetationSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.vegetation);
    }

    private void Update()
    {   
        delayTimer += Time.deltaTime;
        if((delayTimer > jumpDelay))
        {
            bool wasGrounded = isGrounded;
            isGrounded = Physics2D.CircleCast(new Vector2(transform.position.x, transform.position.y-jumpCheckOffset) , jumpCheckRadius, -Vector2.up,0, groundLayer);
            if(!wasGrounded && isGrounded)
            {
                jumping = false;
                gliding = false;
                rb.gravityScale = startGravity;
                canMoveJump = false;
                Invoke("ReenableMove", moveDelay);
            }
        }
        animator.SetBool("isGrounded", isGrounded);
        if(isGrounded)
        {
            jumping = false;
            gliding = false;
            glideSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            spriteRenderer.transform.eulerAngles = Vector3.zero;
            if(jumpsLeft!=maxJumps)
                jumpsLeft = maxJumps;
        }
    }

    void FixedUpdate()
    {
        if(gliding && !disableMovement)
        {
            /*if(moveDir.x == 0 && !gliding)
            {
                rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocityX, 0, acceleration*3*Time.fixedDeltaTime), rb.linearVelocityY);
            }*/
            rb.AddForce(new Vector2(moveDir.x * (gliding ? glideAcceleration : acceleration),0));
            rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocityX, gliding ? -glidingSpeed : -speed, gliding ? glidingSpeed : speed), rb.linearVelocityY);
            if(rb.linearVelocityX != 0)
            {
                spriteRenderer.flipX = rb.linearVelocityX > 0;
            }
        }
        else if(isGrounded)
        {
            if(moveDir.x == 0)
            {
                rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocityX, 0, acceleration*3*Time.fixedDeltaTime), rb.linearVelocityY);
            }
            else if(canMoveJump)
            {
                rb.linearVelocity = new Vector2(0, 0);
                DoJump();
                animator.SetTrigger("WalkJump");
            }
        }
        else if(delayTimer > jumpDelay && jumping && rb.linearVelocityY < 0)
        {
            gliding = true;
            glideSFX.start();
            rb.gravityScale = 1;
        }
        if(gliding)
            spriteRenderer.transform.eulerAngles = new Vector3(0, 0, Mathf.MoveTowardsAngle(spriteRenderer.transform.eulerAngles.z, -moveDir.x * 20, Time.fixedDeltaTime * 100));

    }

    void ReenableMove()
    {
        canMoveJump = true;
    }

    private void OnMove(InputAction.CallbackContext value)
    {
        moveDir = value.ReadValue<Vector2>();
    }
    void Jump(InputAction.CallbackContext value)
    {
        if(jumpsLeft > 0)
        {
            if(jumpsLeft == maxJumps)
            {
                jumpsLeft = maxJumps - 1;
            }
            else
            {
                flySFX.start();
            }
            DoJump();
            if(!disableMovement)
                animator.SetTrigger("Jump");
        }
        else
        {
            jumping = true;
        }
    }
    void DoJump()
    {
        if(disableMovement)
            return;
        
        rb.linearVelocity = new Vector2(rb.linearVelocityX, 0);
        if(moveDir.x * rb.linearVelocityX < 0)
            rb.linearVelocity = new Vector2(Mathf.Clamp(-rb.linearVelocityX, -speed, speed), rb.linearVelocityY);
        if(moveDir.x != 0 && Mathf.Abs(rb.linearVelocityX) < 0.1f)
            rb.linearVelocity = new Vector2(speed * moveDir.x, rb.linearVelocityY);

        float jumpMultipliyer = 1;
        if(rb.linearVelocityY < -1)
            jumpMultipliyer = 0.7f;
        
        int jumpIndex = maxJumps-jumpsLeft;
        if(!isGrounded && jumpIndex == 0)
        {
            jumpIndex = 1;
            jumpsLeft--;
        }
        if(jumpIndex > 0)
            jumping = true;

        rb.AddForce(Quaternion.Euler(0, 0, -moveDir.x * jumpAngle) * Vector2.up * jumpForce[jumpIndex] * jumpMultipliyer, ForceMode2D.Impulse);
        if(rb.linearVelocityX != 0)
            spriteRenderer.flipX = rb.linearVelocityX > 0;
        jumpsLeft--;
        delayTimer = 0;
        isGrounded = false;
    }
    void StopGlide(InputAction.CallbackContext value)
    {
        jumping = false;
        gliding = false;
        rb.gravityScale = startGravity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contactPoint = collision.GetContact(0);

        if (Vector2.Angle(Vector2.up, contactPoint.normal) > 1) return;
        

        if(Vector2.Angle(rb.linearVelocity, transform.position) != 0f)
        footstepsSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        if (collision.gameObject.CompareTag("grass"))
        {
            footstepsSFX.setParameterByName(AudioManager.Instance.Events.material, (float)FMODEvents.MaterialType.grass);
            footstepsSFX.start();
        }
        else if (collision.gameObject.CompareTag("sand"))
        {
            footstepsSFX.setParameterByName(AudioManager.Instance.Events.material, (float)FMODEvents.MaterialType.sand);
            footstepsSFX.start();
        }
        else // Madeira
        {
            footstepsSFX.setParameterByName(AudioManager.Instance.Events.material, (float)FMODEvents.MaterialType.wood);
            footstepsSFX.start();
        }
    }

    /*
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Leaves"))
        {
            vegetationSFX.start();
            Debug.Log("BITCH as");
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (rb.linearVelocity.magnitude == 0f)
        {
            vegetationSFX.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            Debug.Log("SAKJDOASKLOJADSJOKPDS{OIKD IAOP{WD HAWIOP{ DHAIOP DAW");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Leaves"))
        {
            vegetationSFX.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            Debug.Log("WHIGGAS");
        }
    }
    */
}
