using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class SpeedrunTimer : MonoBehaviour
{
    [SerializeField] TMP_Text text;

    TimeSpan span;
    TimeSpan finalTimer;

    void Start()
    {
        //TEMPORARIO, faz com que o timer funcione se você não começar do começo de vdd
        //GameManager.speedrunMode = true;
        //if(GameManager.startTime == DateTime.MinValue)
        //    GameManager.startTime = DateTime.Now;


        if(!GameManager.speedrunMode || GameManager.startTime == DateTime.MinValue)
        {
            text.gameObject.SetActive(false);   
            this.enabled = false;
        }
        StartCoroutine(Display());
    }

    IEnumerator Display()
    {   
        while(true)
        {
            span = DateTime.Now - GameManager.startTime;
            text.text = span.Minutes.ToString() + ":" + span.Seconds.ToString() + ":" + span.Milliseconds.ToString();
            
            yield return null;
        }
    }

    public void StopTimer()
    {
        print("Stopped");
        StopAllCoroutines();
        finalTimer = DateTime.Now - GameManager.startTime;
        GameManager.finalTimerText = finalTimer.Minutes.ToString() + ":" + finalTimer.Seconds.ToString() + ":" + finalTimer.Milliseconds.ToString();
    }
}
