using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    public int damage = 10;
    public float cooldown = 1f;

    float nextTime;

    private void OnTriggerStay(Collider other)
    {
        if (Time.time < nextTime) return;

        PlayerHP player = other.GetComponent<PlayerHP>();

        if (player == null)
        {
          
            player = other.GetComponentInParent<PlayerHP>();
        }

        if (player != null)
        {
            player.TakeDamage(damage);
            nextTime = Time.time + cooldown;
        }
    }
}