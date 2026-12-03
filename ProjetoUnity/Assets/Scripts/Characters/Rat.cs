using System;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Rat : MonoBehaviour
{
    [Header("Essentials")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D col;
    [SerializeField] private Transform player;
    [SerializeField] private Animator anim;
    
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float rotationSpeed = 5f; 
    private bool inHole = false;
    private bool inBranch = false;
    private bool outTree = false;
    private bool needsHole = false;
    private Quaternion rotation, pRotation;
    private float r = 0, maxTreeDist;
    [NonSerialized] public bool active;

    [Header("Tilemap")]
    [SerializeField] private TilemapCollider2D tileCol;

    [Header("Tree")]
    [SerializeField] private LayerMask holeLayer;
    [SerializeField] private BoxCollider2D trunkCol;
    [SerializeField] private Collider2D[] hole = new Collider2D[2];
    [NonSerialized] public Branch actualBranch;
    EventInstance squeakSFX;
    private bool hasStartedMovement = false;
    Coroutine WalkingSFX;

    enum Position
    {
        left,
        middle,
        right
    }
    Position ratPos;
    Position playerPos;

    void Awake()
    {
        active = false;
        Physics2D.IgnoreCollision(col, tileCol);
        foreach(Collider2D h in hole)
        {
            Physics2D.IgnoreCollision(col, h);
        }
        maxTreeDist = trunkCol.size.x/2 + col.size.x/2 * 3;
        ratPos = Position.middle;
    }

    void OnEnable()
    {
        squeakSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.squeak);
        squeakSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        squeakSFX.start();
    }

    void OnDisable()
    {
        squeakSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        if (WalkingSFX != null)
        {
            StopCoroutine(WalkingSFX);
            WalkingSFX = null;
        }
    }

    void Update()
    {
        VerifyPositions();
        Direction();
    }

    void FixedUpdate()
    {
        Move();
        Rotate();
    }

    void VerifyPositions()
    {
        //Rato
        if(trunkCol.transform.position.x - trunkCol.size.x/2 > transform.position.x)
        {
            ratPos = Position.left;
        }
        else if(trunkCol.transform.position.x - trunkCol.size.x/2 < transform.position.x)
        {
            ratPos = Position.right;
        }
        else
        {
            ratPos = Position.middle;
        }

        if(needsHole && inHole)
        {
            Physics2D.IgnoreCollision(trunkCol, col, true);
            ratPos = Position.middle;
        }
        else
        {
            Physics2D.IgnoreCollision(trunkCol, col, false);
        }

        inBranch = actualBranch == PathFinder.playerBranch && PathFinder.playerBranch != null && transform.position.y > actualBranch.transform.position.y - 0.3f;
        outTree = Mathf.Abs(trunkCol.transform.position.x - transform.position.x) > maxTreeDist;
        

        //Player
        if(trunkCol.transform.position.x > player.position.x)
        {
            playerPos = Position.left;
        }
        else if(trunkCol.transform.position.x < player.position.x)
        {
            playerPos = Position.right;
        }

        if(Vector2.Distance(transform.position, player.position) > 35)
        {
            transform.gameObject.SetActive(false);
        }
    }

    void Direction()
    {
        float rZ;
        float rY;
        float rX;
        if(!inBranch && !outTree)
        {
            if(ratPos == Position.left)
            {
                rZ = 90;
                rY = 0;
                if(rb.linearVelocity.y < 0)
                {
                    rX = 180;
                }
                else
                {
                    rX = 0;
                }
            }
            else if(ratPos == Position.right)
            {
                rZ = -90;
                rY = 0;
                if(rb.linearVelocity.y < 0)
                {
                    rX = 0;
                }
                else
                {
                    rX = 180;
                }
            }
            else
            {
                rZ = 0;
                rX = 0;
                if(rb.linearVelocity.x < 0)
                {
                    rY = 180;
                }
                else
                {
                    rY = 0;
                }
            }
        }
        else
        {
            rZ = 0;
            rX = 0;
            if(rb.linearVelocity.x < 0)
            {
                rY = 180;
                if(outTree && Mathf.Abs(rb.linearVelocity.y) > 0.5)
                {
                    rZ = -89;
                }
            }
            else
            {
                rY = 0;
                if(outTree && Mathf.Abs(rb.linearVelocity.y) > 0.5)
                {
                    rZ = 89;
                }
            }
        }

        rotation = Quaternion.Euler(rX, rY, rZ);
    }

    void Move()
    {
        float xSpeed = 0;
        float ySpeed = 0;
        squeakSFX.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));

        bool isMoving = rb.linearVelocity.sqrMagnitude > 0.01f;

        if (isMoving && !hasStartedMovement)
        {
            Debug.Log("Comecou movimento");
            if (WalkingSFX != null) StopCoroutine(WalkingSFX);
            WalkingSFX = StartCoroutine(WalkingPlaySound());
            hasStartedMovement = true;
        } 
        else if (!isMoving && hasStartedMovement)
        {
            Debug.Log("Terminou movimento;");
            if (WalkingSFX != null)
            {
                StopCoroutine(WalkingSFX);
                WalkingSFX = null;
            }
            hasStartedMovement = false;
        }

        if(!inBranch && !outTree)
        {
            rb.gravityScale = 0;
            Physics2D.IgnoreCollision(col, tileCol, true);
            if(ratPos != playerPos && ratPos != Position.middle)
            {
                xSpeed = Mathf.Sign(trunkCol.transform.position.x - transform.position.x) * moveSpeed;
                ySpeed = moveSpeed * FindHole();
                needsHole = true;
                rb.gravityScale = 0;
            }
            else if(ratPos == Position.middle)
            {
                xSpeed = Mathf.Sign(player.position.x - transform.position.x) * moveSpeed;
                ySpeed = rb.linearVelocityY;
                needsHole = true;
                rb.gravityScale = 1;
            }
            else if(ratPos == playerPos)
            {
                xSpeed = Mathf.Sign(trunkCol.transform.position.x - transform.position.x) * moveSpeed;
                ySpeed = moveSpeed * Mathf.Sign(player.position.y - transform.position.y);
                needsHole = false;
                rb.gravityScale = 0;
            }

            if(Mathf.Abs(player.position.y - transform.position.y) < ySpeed * Time.deltaTime && ratPos != Position.middle)
            {
                ySpeed = 0;
            }
        }
        else
        {
            rb.gravityScale = 1;
            Physics2D.IgnoreCollision(col, tileCol, false);
            if(inBranch)
            {
                xSpeed = Mathf.Sign(player.position.x - transform.position.x) * moveSpeed;
            }
            else if(outTree)
            {
                xSpeed = Mathf.Sign(trunkCol.transform.position.x - transform.position.x) * moveSpeed;
            }
            
            ySpeed = rb.linearVelocityY;
        }
        rb.linearVelocity = new Vector2 (xSpeed, ySpeed);
    }

    IEnumerator WalkingPlaySound()
    {
        while (true)
        {
            AudioManager.Instance.PlayOneShot(AudioManager.Instance.Events.ratScratch, transform.position);
            yield return new WaitForSeconds(0.2f);
        }
    }

    float FindHole()
    {
        float[] distances = new float[hole.Length];
        foreach(Collider2D h in hole)
        {
            distances[Array.IndexOf(hole, h)] = Vector2.Distance(transform.position, h.transform.position);
        }
        int closestHoleIndex = Array.IndexOf(distances, Mathf.Min(distances));
        return Mathf.Sign(hole[closestHoleIndex].transform.position.y - transform.position.y);
    }

    void Rotate()
    {
        if(rotation == pRotation && r < 1)
        {
            if(outTree && Mathf.Abs(rb.linearVelocity.y) > 0.2)
            {
                r += rotationSpeed/10000;
            }
            else
            {
                r += rotationSpeed/100;
            }
            
        }
        else
        {
            r = 0;
            pRotation = rotation;
        }
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, r);
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);

    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if(coll.gameObject.layer == Mathf.Log(holeLayer.value, 2))
        {
            inHole = true;
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if(coll.gameObject.layer == Mathf.Log(holeLayer.value, 2))
        {
            inHole = false;
        }
    }
}
