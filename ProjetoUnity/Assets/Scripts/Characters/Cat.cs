using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class Cat : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D col;
    [SerializeField] private Transform player;
    [SerializeField] private float branchOffset = 0.5f;
    [SerializeField] private float timeDiv = 5;
    [SerializeField] private float speed = 1f;
    [SerializeField] private Transform actualTarget;    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private LayerMask groundLayer;

    public Branch actualBranch;

    private PathFinder pathFinder;
    private Transform target;
    private IList<Branch> myPath = new List<Branch>();
    private IEnumerator walk;
    private IEnumerator behaviour;
    private int j = 1;
    private bool isGrounded;
    private bool hitted;
    EventInstance meowSFX;
    EventInstance jumpSFX;

    private void Start()
    {
        pathFinder = PathFinder.instance;
        behaviour = Behaviour();

        meowSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.meow);
        jumpSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.jump);

        meowSFX.start();

        StartCoroutine(behaviour);
    }

    private void Update()
    {
        if (Physics2D.CircleCast(transform.position - Vector3.up * .85f, 0.5f, -Vector2.up, 0, groundLayer))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
        animator.SetBool("isGrounded", isGrounded);
    }


    IEnumerator Behaviour()
    {
        yield return null;
        while (true)
        {
            if (actualBranch != null && PathFinder.lastBranch != null && isGrounded && rb.linearVelocity.magnitude == 0)
            {
                SetTarget();
                yield return new WaitForSeconds(1);
                if (target)
                {
                    actualTarget.position = target.position + Vector3.up * branchOffset;
                    yield return new WaitForSeconds(0.1f);
                    SetMovement();
                    FlipSprite();
                }     
            }
            yield return null;
        }
    }

    void SetTarget()
    {
        if (actualBranch == PathFinder.lastBranch)
        {
            target = player;
            return;
        }
        else
        {
            myPath = pathFinder.FindShortestPath(actualBranch);
            if (myPath != null)
            {
                if (j <= myPath.Count)
                {
                    target = myPath[myPath.Count - j].transform;
                    return;
                }
                else
                {
                    j = 1;
                }
            }
        }
    }

    void SetMovement()
    {
        if (isGrounded && rb.linearVelocity.magnitude < .1)
        {
            if (Mathf.Abs(transform.position.x - target.position.x) < 6f && Mathf.Abs(transform.position.y - target.transform.position.y) <= 1.5f)
            {
                walk = Walk();
                StartCoroutine(walk);
            }
            else
            {
                rb.linearVelocity = Jump();
            }
        }
    }

    void FlipSprite()
    {
        if (rb.linearVelocity.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (rb.linearVelocity.x < 0)
        {
            spriteRenderer.flipX = false;
        }
    }


    IEnumerator Walk()
    {
        bool reachedTarget = true;
        while (Mathf.Abs(transform.position.x - target.position.x) > 0.1f)
        {
            rb.linearVelocity = new Vector2(Mathf.Sign(target.position.x - transform.position.x) * speed, rb.linearVelocity.y);
            if (hitted)
            {
                hitted = false;
                reachedTarget = false;
                break;
            }
            yield return null;
        }
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (reachedTarget)
        {
            actualBranch = myPath[myPath.Count - j];
        }
    }
    Vector2 Jump()
    {
        Vector2 dir = target.position - transform.position;
        
        float g = Physics2D.gravity.y * -rb.gravityScale;
        float time = Mathf.Abs(dir.x / timeDiv);
        float step = time/10;
        Vector2 colPos = Vector2.zero;
        Vector2 normal = Vector2.zero;
        Transform colBranch = null;
        float sx;
        float sy;


        int i = 0;
        while(i < 40)
        {

            float vx = dir.x / time;
            float vy = (dir.y + 0.5f * g * time * time) / time;

            for (float t = .1f; t < time; t += 0.02f)
            {
                sx = transform.position.x + vx * t;
                sy = transform.position.y + vy * t - 0.5f * g * t * t;

                RaycastHit2D targeted = Physics2D.BoxCast(new Vector2(sx, sy), col.size, 0, Vector2.zero, 0.1f, targetLayer);
                RaycastHit2D grounded = Physics2D.BoxCast(new Vector2(sx, sy), col.size, 0, Vector2.zero, 0.1f, LayerMask.GetMask("Ground"));

                if (targeted)
                {
                    jumpSFX.start();
                    j=1;
                    actualBranch = null;
                    return new Vector2(vx, vy);
                }
                else if (grounded)
                {
                    normal = grounded.normal;
                    colPos = grounded.point;
                    colBranch = grounded.transform;
                    break;
                }
            }

            if (normal.y != 0)
            {
                if(colBranch == actualBranch)
                {
                    time += step;
                }
                else
                {
                    time -= step;
                }
                
            }
            else if (colPos.y < actualTarget.position.y)
            {
                time += step;
            }
            else
            {
                time -= step;
            }

            if(time < .5f || time > 10f)
            {
                j++;
                SetTarget();
                return Jump();
            }
            i++;
        }
        j++;
        return Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            rb.linearVelocity = Vector2.zero;
        }
        if (collision.gameObject.name == "Player")
        {
            hitted = true;
        }
    }
}
