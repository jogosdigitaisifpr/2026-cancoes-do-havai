using UnityEngine;
using UnityEngine.Events;

public class BreakableBranch : MonoBehaviour
{
    public UnityEvent OnBreak;
    [SerializeField] float timeToBreak = 2;
    bool whole = true;

    void BreakBranch()
    {
        OnBreak.Invoke();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(whole)
        {
            whole = false;
            Invoke("BreakBranch", timeToBreak);
        }
    }
}
