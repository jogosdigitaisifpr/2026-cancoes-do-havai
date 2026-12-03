using System;
using TMPro;
using UnityEngine;

public class FinalTimer : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    void Start()
    {
        if(!GameManager.speedrunMode || GameManager.startTime == DateTime.MinValue)
        {
            text.gameObject.SetActive(false);
            this.enabled = false;
        }
        text.text = GameManager.finalTimerText;
    }
}
