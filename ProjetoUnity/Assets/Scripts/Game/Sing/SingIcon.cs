using System;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class SingIcon : MonoBehaviour
{
    [SerializeField] Color startColor;
    [SerializeField] Color targetColor;
    [SerializeField] Image image;
    [SerializeField] InputActionReference inputAction;
    InputAction action;

    void Start()
    {
        image.color = startColor;
        if(inputAction != null)
        {
            action = inputAction.ToInputAction();
            action.performed += OnSing;
            action.canceled += OnStopSing;
        }
    }

    void OnDestroy()
    {
        if(action != null)
        {
            action.performed -= OnSing;
            action.canceled -= OnStopSing;
        }
    }

    public void SimulateSing()
    {
        image.color = targetColor;
        Invoke("StopSing", 0.2f);
    }
    void StopSing()
    {
        image.color = startColor;
    }
    private void OnSing(InputAction.CallbackContext value)
    {
        image.color = targetColor;
    }
    private void OnStopSing(InputAction.CallbackContext value)
    {
        image.color = startColor;
    }
}
