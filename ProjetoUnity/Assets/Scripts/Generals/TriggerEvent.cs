using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    public UnityEvent onCollide;
    bool disable;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(disable)
            return;
        onCollide.Invoke();
        disable = true;
        Invoke("Enable", 1);
    }

    void Enable()
    {
        disable = false;
    }
}
