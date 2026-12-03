using System;
using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Kitten : MonoBehaviour
{
    [Header("Essentials")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D col;
    [SerializeField] private Transform player;
    [SerializeField] private Animator anim;

    [Header("Movement")]
    [SerializeField] private int jumpAttempts;
    [SerializeField] private float moveSpeed = 1;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float moveDelay = 2;
    [SerializeField] private float timeStep = 0.01f;
    [SerializeField] private float timeInterval = .2f;
    [SerializeField] private float minTime = 1f, maxTime = 8;
    [SerializeField] private float circleCastRadius = 0.5f;
    [SerializeField] private float circleCastDistance = 0.9f;
    [SerializeField] private float velLimit = 0.2f;
    [SerializeField] private float jumpDelay = 0.2f;
    private int cantJump;
    private IEnumerator behaviour;
    private Quaternion rotation;
    private Quaternion pRotation;
    private float r = 0;
    private bool isGrounded;
    private bool isJumping;
    private bool isWalking;

    [Header("PathFinder")]
    [SerializeField] private Transform actualTarget;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float branchOffset;

    [NonSerialized] public Branch actualBranch;
    private Branch previousBranch;
    private IList<Branch> myPath = new List<Branch>();
    private PathFinder pathFinder;
    private Transform target;

    [Header("Sounds")]
    private EventInstance meowSFX;
    private EventInstance jumpSFX;


    void Start()
    {
        pathFinder = PathFinder.instance;

        meowSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.meow);
        jumpSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.jump);

        behaviour = Behaviour();
        cantJump = 0;

        meowSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        meowSFX.start();

        StartCoroutine(behaviour);
    }

    void Update()
    {
        Ground();
        Animate();
    }

    void FixedUpdate()
    {
        Rotate();
        Move();
    }

    private void OnDisable()
    {
        meowSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }

    IEnumerator Behaviour()
    {
        while (true)
        {
            if (actualBranch != null && PathFinder.lastBranch != null && isGrounded && !isWalking && !isJumping)
            {
                target = SetTarget();

                if (target == null)
                {
                    yield return null;
                    continue;
                }

                yield return new WaitForSeconds(moveDelay);
                actualTarget.position = target.position + Vector3.up * branchOffset;
                yield return null;
                Backup();
                SetMovement();
            }
            else
            {
                yield return null;
            }
        }
    }

    void Ground()
    {
        isGrounded = Physics2D.CircleCast(transform.position - Vector3.up * circleCastDistance, circleCastRadius, -Vector2.up, 0, groundLayer);

        if (isGrounded && actualBranch != null)
        {
            Collider2D branchCol = actualBranch.GetComponent<Collider2D>();
            if (branchCol != null && !col.IsTouching(branchCol))
                actualBranch = null;
        }
    }

    void Animate()
    {
        float rX = 0;
        float rY = rotation.eulerAngles.y;
        float rZ = 0;

        if (Mathf.Abs(rb.linearVelocity.x) > velLimit)
        {
            if (rb.linearVelocity.x < velLimit)
            {
                rY = 180;
            }
            else if (rb.linearVelocity.x > velLimit)
            {
                rY = 0;
            }
        }
        
        if (Mathf.Abs(rb.linearVelocity.y) > velLimit)
        {
            if (rb.linearVelocity.y > velLimit)
            {
                rZ = 10;
            }
            else if (rb.linearVelocity.y < velLimit)
            {
                rZ = -10;
            }
        }
        else
        {
            rZ = 0;
        }
        

        rotation = Quaternion.Euler(rX, rY, rZ);

        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocityX));
        anim.SetFloat("yVelocity", rb.linearVelocityY);
    }

    void Backup()
    {
        if(actualBranch != null || actualBranch != previousBranch)
        {
            previousBranch = actualBranch;
        }
    }

    void Rotate()
    {
        if (rotation == pRotation && r < 1)
        {
            r += rotationSpeed / 100;
        }
        else
        {
            r = 0;
            pRotation = rotation;
        }
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, r);
    }

    void SetMovement()
    {
        if (isGrounded)
        {
            if (actualBranch == null)
            {
                actualBranch = previousBranch;
            }
            if(target.position.y == actualBranch.transform.position.y && Mathf.Abs(target.position.x - actualBranch.transform.position.x) < 3f)
            {
                isWalking = true;
            }
            else
            {
                isJumping = true;
            }
        }
    }

    void Move()
    {
        meowSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        jumpSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));

        if (isJumping)
        {
            anim.SetTrigger("Focusing");
            Invoke("Jump", jumpDelay);
            isJumping = false;
        }
        else if (isWalking)
        {
            Walk();
        }
    }

    void Walk()
    {
        if (Mathf.Abs(target.position.x - transform.position.x) > 0.1f)
        {
            rb.linearVelocity = new Vector2(Mathf.Sign(target.position.x - transform.position.x) * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            isWalking = false;
            target = SetTarget();
            SetMovement();
        }
    }

    void Jump()
    {
        Vector2 relativePosition = target.position - transform.position;
        float gravity = Physics2D.gravity.y * -rb.gravityScale;

        float time = minTime;

        while (time <= maxTime)
        {
            float vx = relativePosition.x / time;
            float vy = (relativePosition.y + .5f * gravity * time * time) / time;

            for (float t = 0.1f; t < time; t += timeStep)
            {
                float x = transform.position.x + vx * t;
                float y = transform.position.y + vy * t - 0.5f * gravity * t * t;

                if (Physics2D.BoxCast(new Vector2(x, y), col.size, 0, Vector2.zero, 0, targetLayer))
                {
                    jumpSFX.start();    

                    anim.SetTrigger("jump");
                    rb.linearVelocity = new Vector2(vx, vy);
                    actualBranch = null;
                    return;
                }

                if (Physics2D.BoxCast(new Vector2(x, y), col.size, 0, Vector2.zero, 0, groundLayer))
                {
                    break;
                }
            }
            time += timeStep;
        }
        cantJump ++;
        anim.SetFloat("Fails", cantJump);
    }

    Transform SetTarget()
    {
        if (actualBranch == PathFinder.lastBranch)
        {
            return player;
        }
        else if(cantJump >= jumpAttempts)
        {
            cantJump = 0;
            return actualBranch.transform;
        }
        else
        {
            myPath = pathFinder.FindShortestPath(actualBranch);
            if (myPath == null || myPath.Count == 0)
                return null;

            return myPath[myPath.Count - 1].transform;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == Mathf.Log(groundLayer, 2))
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}