using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Rendering;
using FMOD.Studio;
using FMODUnity;

public class LifeSystem : MonoBehaviour
{
    [SerializeField] float vulnerableTime = 12.5f;
    [SerializeField] float iFramesDuration = 3;
    [SerializeField] float knockbackForce = 10;
    [SerializeField] float damageEffectIntensity = .3f;
    [SerializeField] float damageEffectSpeed = 2;
    [SerializeField] float overlayScale = 3;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] LayerMask damageLayer;
    [SerializeField] Color damageColor;
    [SerializeField] Transform damageOverlay;
    [SerializeField] UnityEngine.UI.Image fadeOverlay;
    [SerializeField] Movement movement;
    [SerializeField] Transform spawn;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] SpriteRenderer spriteRenderer;
    bool vulnerable;
    bool invincible;
    Coroutine effectRoutine;

    EventInstance damageSFX;
    EventInstance heartbeatSFX;
    EventInstance gameOverSFX;

    void Start()
    {
        damageOverlay.GetComponent<UnityEngine.UI.Image>().color = damageColor;

        damageSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.birdDamage);
        heartbeatSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.heartbeat);
        gameOverSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.gameOver);
    }

    public void InstaDeath()
    {
        StartCoroutine(DeathEffect());
    }

    IEnumerator DamageEffect()
    {
        heartbeatSFX.start();
        RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.damage, 1);

        float timer = 0;
        while(damageOverlay.localScale.x > 1f)
        {
            damageOverlay.localScale = Vector3.MoveTowards(damageOverlay.localScale, Vector3.one, overlayScale*2*Time.deltaTime);
            yield return null;
        }
        while(vulnerable)
        {
            timer += Time.deltaTime;
            damageOverlay.localScale = 
            (1 + damageEffectIntensity*-Mathf.Sin(2*Mathf.PI * timer/damageEffectSpeed)) * Vector3.one;
            RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.damage, 1 - damageEffectIntensity * -Mathf.Log(2 * Mathf.PI * timer / damageEffectSpeed));
            yield return null;
        }
        
        while(damageOverlay.localScale.x < overlayScale)
        {
            damageOverlay.localScale = Vector3.MoveTowards(damageOverlay.localScale, Vector3.one*overlayScale, Time.deltaTime*overlayScale/2);
            yield return null;
        }
    }

    IEnumerator DeathEffect()
    {
        if(movement)
            movement.disableMovement = true;
        UnityEngine.UI.Image effectImage = damageOverlay.GetComponent<UnityEngine.UI.Image>();
        float timer = 0;
        float transitionTime = 1f;;
        while(timer < transitionTime)
        {
            timer += Time.deltaTime;
            damageOverlay.localScale = Vector3.MoveTowards(damageOverlay.localScale, Vector3.one * 0.1f, Time.deltaTime);
            fadeOverlay.color = Color.Lerp(fadeOverlay.color, Color.black, timer/transitionTime);
            effectImage.color = Color.Lerp(effectImage.color, Color.black, timer/transitionTime);
            yield return null;
        }
        gameOverSFX.start();
        transform.position = spawn.position;
        vulnerable = false;
        yield return new WaitForSeconds(1.5f);
        timer = 0;
        effectImage.color = damageColor;
        damageOverlay.localScale = Vector3.one * overlayScale;
        while(timer < 3)
        {
            timer += Time.deltaTime;
            fadeOverlay.color = Color.Lerp(Color.black, new Color(0,0,0,0), timer/3);
            yield return null;
        }
        fadeOverlay.color = new Color(0,0,0,0);
        if(movement)
            movement.disableMovement = false;
    }

    void Unvulnerable()
    {
        heartbeatSFX.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.damage, 0);
        vulnerable = false;
    }
    void UnIFrames()
    {
        invincible = false;
        int playerIntLayer = (int)Mathf.Log(playerLayer.value, 2);
        int damageIntLayer = (int)Mathf.Log(damageLayer.value, 2);
        Physics2D.IgnoreLayerCollision(playerIntLayer, damageIntLayer, false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if((1 << collision.gameObject.layer) == damageLayer && !invincible)
        {
            damageSFX.setParameterByName(AudioManager.Instance.Events.isSmall, collision.gameObject.CompareTag("Cat") ? 0 : 1 );
            damageSFX.start();
            int knockbackDirection = (collision.transform.position.x - transform.position.x >= 0) ? 1 : -1;
            rb.AddForce(Quaternion.Euler(0, 0, knockbackDirection * 45) * Vector2.up * knockbackForce, ForceMode2D.Impulse);
            if(vulnerable)
            {
                heartbeatSFX.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.damage, 0);
                StartCoroutine(DeathEffect());
                if(effectRoutine != null)
                    StopCoroutine(effectRoutine);
                return;
            }
            vulnerable = true;
            invincible = true;
            int playerIntLayer = (int)Mathf.Log(playerLayer.value, 2);
            int damageIntLayer = (int)Mathf.Log(damageLayer.value, 2);
            Physics2D.IgnoreLayerCollision(playerIntLayer, damageIntLayer, true);
            Invoke("UnIFrames", iFramesDuration);
            Invoke("Unvulnerable", vulnerableTime);
            spriteRenderer.flipX = rb.linearVelocityX > 0;
            if(effectRoutine != null)
                StopCoroutine(effectRoutine);
            effectRoutine = StartCoroutine(DamageEffect());
        }
    }
}
