using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public OrderManager orderManager;
    public Spawner spawner;
    public PlayerState playerState;

    public bool isPlaying = false;

    public IceCreamUIManager uiManager;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartLevel();
        uiManager.GenerateUI();
        Debug.Log("Generando UI con " + orderManager.order.Count + " elementos");
    }

    public void StartLevel()
    {
        isPlaying = true;
        spawner.StartSpawning();
    }

    public void CompleteLevel()
    {
        isPlaying = false;
        spawner.StopSpawning();
        Debug.Log("Nivel completado!");
    }

    public void GameOver()
    {
        isPlaying = false;
        spawner.StopSpawning();
        Debug.Log("Game Over");
    }
}