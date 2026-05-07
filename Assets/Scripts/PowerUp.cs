using UnityEngine;
using System.Collections;

public class PowerUp : MonoBehaviour
{
    public float speedMultiplier = 2.5f; // У скільки разів пришвидшити
    public int boostedDamage = 100;      // Шкода під час бусту (ваншот)
    public float duration = 10f;         // Тривалість

    private void OnTriggerEnter(Collider other)
    {
        // Перевір, щоб у гравця в інспекторі стояв Tag: Player
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ApplyBoost(other.gameObject));

            // Ховаємо бустер
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
        }
    }

    IEnumerator ApplyBoost(GameObject player)
    {
        // 1. ПОШУК СКРИПТА РУХУ (ШУКАЄМО ЗМІННУ speed)
        MonoBehaviour moveScript = null;
        var allMono = player.GetComponents<MonoBehaviour>();
        foreach (var m in allMono)
        {
            if (m.GetType().GetField("speed") != null)
            {
                moveScript = m;
                break;
            }
        }

        // 2. ПОШУК СКРИПТА СТРІЛЬБИ (WeaponShoot)
        WeaponShoot weapon = player.GetComponentInChildren<WeaponShoot>();

        float originalSpeed = 0;
        GameObject originalBulletPrefab = null;

        // Застосовуємо ефекти
        if (moveScript != null)
        {
            var field = moveScript.GetType().GetField("speed");
            originalSpeed = (float)field.GetValue(moveScript);
            field.SetValue(moveScript, originalSpeed * speedMultiplier);
        }

        if (weapon != null)
        {
            originalBulletPrefab = weapon.bulletPrefab;
            // Створюємо тимчасовий префаб для сильної кулі (опціонально) 
            // або просто запам'ятовуємо стан (нижче простіший метод)
        }

        // Глобальна змінна для шкоди (найпростіший шлях для ваншоту)
        PlayerStats.isBoosted = true;

        yield return new WaitForSeconds(duration);

        // Повертаємо все назад
        if (moveScript != null)
        {
            moveScript.GetType().GetField("speed").SetValue(moveScript, originalSpeed);
        }

        PlayerStats.isBoosted = false;

        Destroy(gameObject);
    }
}

// Допоміжний клас для відстеження стану бусту
public static class PlayerStats
{
    public static bool isBoosted = false;
}