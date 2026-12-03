using UnityEngine;

public class Flower : MonoBehaviour
{
    public void Drink()
    {
        GameManager gameManager = GameManager.GetInstance();
        gameManager.IncreaseObjectiveCounter();
        gameManager.UpdateDisplay();
        gameObject.layer = 0;
    }
}
