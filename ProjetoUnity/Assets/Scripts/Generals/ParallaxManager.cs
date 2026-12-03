using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject leftParallax;
    [SerializeField] private GameObject rightParallax;

    private void Update()
    {
        if (player.transform.position.x - transform.position.x < 2)
        {
            if (player.transform.position.x >= transform.position.x)
            {
                leftParallax.SetActive(false);
                rightParallax.SetActive(true);
            }
            else if(player.transform.position.x < transform.position.x)
            {
                leftParallax.SetActive(true);
                rightParallax.SetActive(false);
            }
        }
    }

}
