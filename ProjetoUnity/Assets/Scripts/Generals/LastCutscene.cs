using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LastCutscene : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float delay;

    void Start()
    {
        Invoke("ActiveText", delay);
    }

    void Update()
    {
        if(text.gameObject.activeSelf)
        {
            text.alpha = 0.6f+ .5f*Mathf.Sin(Time.time*2);

            if(Keyboard.current.anyKey.isPressed)
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }

    void ActiveText()
    {
        text.gameObject.SetActive(true);
    }
}
