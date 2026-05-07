using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    public int hp = 10;
    public int maxHp = 10;

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        hp = Mathf.Clamp(hp, 0, maxHp);

        if (hp <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        Debug.Log("Game Over!");
    }

    public void Heal(int amount)
    {
        hp += amount;
        hp = Mathf.Clamp(hp, 0, maxHp);
    }
}