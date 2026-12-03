using UnityEngine;

public class adTutorial : MonoBehaviour
{
    public tutorialLetters tutorial;
    public CameraFollower cameraFollower;

    void Update()
    {
        if (cameraFollower.olhando)
        {
            tutorial.avancarWS = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            tutorial.avancarAD = true;
        }
    }
}