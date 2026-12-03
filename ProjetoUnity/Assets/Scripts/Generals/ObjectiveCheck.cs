using UnityEngine;

public class ObjectiveCheck : MonoBehaviour
{
    [SerializeField] Objectives.levelObjectives objetive;

    GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.GetInstance();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(gameManager.currentObjective == (int)objetive)
        {
            gameManager.advanceObjective();
        }
    }
}
