using System;
using Unity.VisualScripting;
using UnityEngine;

public class VersusBird : MonoBehaviour
{
    [SerializeField] float knockbackForce = 10;
    [SerializeField] Rigidbody2D player;
    [SerializeField] Collider2D blockingCollider;
    
    public void OnSucess()
    {
        blockingCollider.enabled = false;
    }

    public void OnFail()
    {
        Vector2 direction = new Vector2(Mathf.Clamp(player.transform.position.x - transform.position.x, -1, 1), .7f).normalized;
        player.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }
}
