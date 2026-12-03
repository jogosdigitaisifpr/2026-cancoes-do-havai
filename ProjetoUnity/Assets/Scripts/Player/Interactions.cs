using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Interactions : MonoBehaviour
{
    [SerializeField] float interactionDuration = 1;
    [SerializeField] float fadeDuration = .6f;
    [SerializeField] LayerMask interactionLayer;
    [SerializeField] Rigidbody2D rb;

    float timer;
    bool interacting;
    bool fading;
    GameObject interactable;

    InputAction interact;
    [SerializeField] UnityEngine.UI.Image icon;
    [SerializeField] GameObject iconObject;
    [SerializeField] InputActionAsset inputActions;
    void Awake()
    {
        interact = InputSystem.actions.FindAction("Interact");
        interact.started += StartInteract;
        interact.canceled += StopInteract;
    }

    void OnDestroy()
    {
        interact.started -= StartInteract;
        interact.canceled -= StopInteract;
    }

    void Update()
    {
        if(interacting && interactable)
        {
            timer += Time.deltaTime;
            icon.fillAmount = timer/interactionDuration;
            if(timer/interactionDuration >= 1)
            {
                if (interactable.gameObject.CompareTag("Flower")) AudioManager.Instance.PlayOneShot(AudioManager.Instance.Events.drinkFlower, transform.position);
                else if (interactable.gameObject.CompareTag("Herb")) AudioManager.Instance.PlayOneShot(AudioManager.Instance.Events.grabHerb, transform.position);
                Interact();
                fading = true;
                timer = 0;
                interactable = null;
                StopInteract(new InputAction.CallbackContext());
            }
        }
        if(fading)
        {
            timer += Time.deltaTime;
            iconObject.transform.localScale = Vector3.one * (1 - timer/fadeDuration);
            if(timer >= fadeDuration)
            {
                fading = false;
                timer = 0;
                iconObject.SetActive(false);
            }
        }
    }

    void Interact()
    {
        interactable.GetComponent<Interactable>().Interact();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int mask = 1 << collision.gameObject.layer;
        if((mask & interactionLayer.value) == 0)
            return;
        if(!interactable)
            interactable = collision.gameObject;
        iconObject.SetActive(true);
        fading = false;
        iconObject.transform.localScale = Vector3.one;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        int mask = 1 << collision.gameObject.layer;
        if((mask & interactionLayer.value) == 0)
            return;
        if(interactable == collision.gameObject)
            interactable = null;
        icon.fillAmount = 1;
        iconObject.SetActive(false);
    }
    public void StartInteract(InputAction.CallbackContext value)
    {
        interacting = true;
        icon.color = Color.red;
        icon.fillAmount = 0;
        timer =  0;
    }

    public void StopInteract(InputAction.CallbackContext value)
    {
        interacting = false;
        icon.fillAmount = 1;
        icon.color = new Color(1, .7f, 0);
    }
}