using System;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] UnityEvent OnInteract;
    public void Interact()
    {
        if(OnInteract != null)
            OnInteract.Invoke();
    }
}