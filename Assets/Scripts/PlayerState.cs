using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public int lives = 3;

    public void LoseLife()
    {
        lives--;
        Debug.Log("Vida perdida. Vidas restantes: " + lives);

        if (lives <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }
}