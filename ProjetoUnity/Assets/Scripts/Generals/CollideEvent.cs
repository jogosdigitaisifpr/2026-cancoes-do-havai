using UnityEngine;
using UnityEngine.Events;

public class CollideEvent : MonoBehaviour
{
    public UnityEvent onCollide;
    bool disable;
    void OnCollisionEnter2D(Collision2D collision)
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
