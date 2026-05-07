using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 30f;
    public int normalDamage = 1;
    public int boostedDamage = 100;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            // якщо буст активний Ч наносимо 100 шкоди, €кщо н≥ Ч звичайну
            int finalDamage = PlayerStats.isBoosted ? boostedDamage : normalDamage;
            enemy.TakeDamage(finalDamage);
        }

        Destroy(gameObject);
    }
}