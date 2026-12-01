using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    public SnowballController snowballController;
    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }
        isGameOver = true;
        snowballController.enabled = false;
        Debug.Log("Game Over!");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
