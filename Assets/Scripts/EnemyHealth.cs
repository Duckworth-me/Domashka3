using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 3;
    public int maxhp;
    private WaveManager wm;

    private void Start()
    {
        maxhp = hp;
        wm = FindObjectOfType<WaveManager>();
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        Debug.Log(name + " hp: " + hp);

        if (hp <= 0)
        {
            wm.EnemyDied();
            Destroy(gameObject);
        }
    }
}