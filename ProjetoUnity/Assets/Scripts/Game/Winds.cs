using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Winds : MonoBehaviour
{
    [SerializeField] float averageInterval = 7.5f;
    [SerializeField] float deviation = 1;
    [SerializeField] float[] windIntensity;
    [SerializeField] float[] windDuration;
    [SerializeField] float effectsReverseDelay = .5f;

    [SerializeField] ParticleSystem windParticles;

    [SerializeField] UnityEvent onWindStart;
    [SerializeField] UnityEvent onWindStop;
    [SerializeField] Rigidbody2D player;

     int direction = 1;
    int index;
    float timer = 0;
    float interval;

    void Start()
    {
        StartCoroutine(Wind());
    }

    IEnumerator Wind()
    {
        index = Random.Range(0, windIntensity.Length);
        yield return new WaitForSeconds(averageInterval);
        SetupEffects();
        while(true)
        {
            timer += Time.deltaTime;
            if(timer >= windDuration[index])
            {
                timer = 0;
                interval = averageInterval + Random.Range(-deviation, deviation);
                onWindStop.Invoke();

                yield return new WaitForSeconds(interval - effectsReverseDelay);

                index = Random.Range(0, windIntensity.Length);
                direction = Random.Range(0, 2)==1? 1 : -1;
                SetupEffects();
                
                yield return new WaitForSeconds(effectsReverseDelay);
            }

            player.AddForce(Vector2.right * direction * windIntensity[index]);
            yield return null;
        }
    }

    void SetupEffects()
    {
        windParticles.Stop();
        windParticles.transform.eulerAngles = new Vector3(0, 90 * direction, 0);
        ParticleSystem.MainModule main = windParticles.main;
        main.duration = windDuration[index];
        windParticles.Play();

        onWindStart.Invoke();
    }
}
