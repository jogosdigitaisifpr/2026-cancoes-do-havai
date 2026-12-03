using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Checkpoints : MonoBehaviour
{
    
    InputAction place;
    [SerializeField] float timeToPlace = 2;
    [SerializeField] GameObject spawn;
    [SerializeField] InputActionAsset inputActions;
    public tutorialLetters tutorial;
    Coroutine coroutine;
    float timer;
    bool coroutineInPlay;

    EventInstance putEggSFX;

    void Awake()
    {
        place = inputActions.FindAction("Checkpoint");

        place.performed += PlaceCheckpoint;
        place.canceled += CancelPlaceCheckpoint;
    }

    void Start()
    {
        putEggSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.putEgg);

        if (!GameManager.easyMode)
        {
            spawn.GetComponent<SpriteRenderer>().color = Color.clear;
            place.performed -= PlaceCheckpoint;
            place.canceled -= CancelPlaceCheckpoint;
            this.enabled = false;
        }
    }

    void OnDestroy()
    {
        place.performed -= PlaceCheckpoint;
        place.canceled -= CancelPlaceCheckpoint;
    }

    IEnumerator PlaceTimer()
    {
        coroutineInPlay = true;
        Vector3 startPosition = transform.position;
        transform.position = new Vector3(transform.position.x, transform.position.y, -1f);
        while(true)
        {
            timer += Time.deltaTime;
            if(timer >= timeToPlace)
            {
                if((transform.position - startPosition).magnitude < 1f)
                {
                    putEggSFX.start();
                    spawn.transform.position = transform.position;
                    tutorial.avancarCheckpoint = true;

                }
                break;
            }

            yield return null;
        }
        coroutineInPlay = false;
    }

    void PlaceCheckpoint(InputAction.CallbackContext value)
    {
        if(!coroutineInPlay) 
            coroutine = StartCoroutine(PlaceTimer());
        
    }

    void CancelPlaceCheckpoint(InputAction.CallbackContext value)
    {
        if(coroutineInPlay)
            StopCoroutine(coroutine);
        timer = 0;
        coroutineInPlay = false;
    }
}
