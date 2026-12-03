using UnityEngine;
using UnityEngine.Events;

public class SingChallenge : MonoBehaviour
{
    [SerializeField] float sucessDelay = .5f;
    [SerializeField] float failDelay = .5f;
    [SerializeField] UnityEvent sucessEvent;
    [SerializeField] UnityEvent failEvent;
    [SerializeField] UnityEvent sucessEvent2;
    [SerializeField] UnityEvent failEvent2;
    bool firstSucess = false;
    public void OnSucess()
    {
        Invoke("Sucess", sucessDelay);
    }
    void Sucess()
    {
        if(!firstSucess)
        {
            sucessEvent.Invoke();
            firstSucess = true;
            return;
        }
        sucessEvent2.Invoke();
    }
    public void OnFail()
    {
        Invoke("Fail", failDelay);

    }
    void Fail()
    {
        if(!firstSucess)
        {
            failEvent.Invoke();
            return;
        }
        failEvent2.Invoke();
    }
}
