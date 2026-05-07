using UnityEngine;

public class MedkitPickup : MonoBehaviour
{
    public int healAmount = 5;

    private void OnTriggerEnter(Collider other)
    {
        
        PlayerHP player = other.GetComponent<PlayerHP>();

        if (player != null)
        {
            
            player.Heal(healAmount);

            
            Destroy(gameObject);
        }
    }
}