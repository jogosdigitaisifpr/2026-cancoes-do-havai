using UnityEngine;
using UnityEngine.Events;

public class DelayedEvent : MonoBehaviour
{
    public UnityEvent dEvent;
    [SerializeField] float delay = 1;

    public void CallEvent()
    {
        Invoke("Event", delay);
    }

    void Event()
    {
        dEvent.Invoke();
    }
}
