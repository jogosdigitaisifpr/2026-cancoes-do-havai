using System;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using NUnit.Framework;

public class GuideArrow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private List<Transform> targets;
    [SerializeField] private SpriteRenderer sprite;
    private Transform actualTarget;

    [Header("Relative")]
    [SerializeField] private float playerDist;
    [SerializeField] private float offset;

    [Header("Movement")]
    [SerializeField] private float oscilationSpeed;
    [SerializeField] private float oscilationValue;
    [SerializeField] private float moveSpeed;


    private bool isAbove;
    private Vector2 pos;

    void Update()
    {
        SetActualTarget();
        SetPosition();
        VerifyPos();
    }

    void FixedUpdate()
    {
        if(actualTarget)
        {
            Rotate();
            Move();
        }
    }

    void SetActualTarget()
    {
        if(targets.Count > 0)
        {
            if(actualTarget == null)
            {
                actualTarget = targets[0];
            }
            else
            {
                foreach(Transform t in targets)
                {
                    if(Vector2.Distance(t.position, player.position) < Vector2.Distance(actualTarget.position, player.position))
                    {
                        actualTarget = t;
                    }
                }
            }
        }
        else
        {
            Destroy(this);
        }
    }

    void VerifyPos()
    {
        isAbove = Vector2.Distance(actualTarget.position, player.position) <= playerDist * 2;
    }

    void SetPosition()
    {
        if(!isAbove)
        {
            Vector2 dir = (actualTarget.position - player.position).normalized;
            pos = (Vector2)player.position + dir * playerDist;
        }
        else if(isAbove)
        {
            pos = (Vector2)actualTarget.position + Vector2.up * Mathf.Sin(Time.time * oscilationSpeed) * oscilationValue + Vector2.up * offset;
        }
    }

    void Move()
    {
        transform.position = Vector2.MoveTowards(transform.position, pos, moveSpeed * (isAbove?1:3) * Time.deltaTime);
    }

    void Rotate()
    {
        Vector2 dir = (actualTarget.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, -angle);
    }

    public void DeleteTarget(Transform tt)
    {
        if(targets.Contains(tt))
        {
            targets.Remove(tt);
        }
        actualTarget = null;
    }

    public void AddTarget(Transform tt)
    {
        targets.Add(tt);
    }
}
