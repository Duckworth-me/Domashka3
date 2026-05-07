using UnityEngine;
using System.Collections;

public class GravityBooster : MonoBehaviour
{
    public float levitationHeight = 5f; // На скільки підняти вгору
    public float duration = 10f;        // Скільки тримати в повітрі

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Levitate(other.gameObject));

            // Робимо бустер невидимим і вимикаємо колайдер, щоб не спрацював ще раз
            if (GetComponent<MeshRenderer>() != null) GetComponent<MeshRenderer>().enabled = false;
            if (GetComponent<Collider>() != null) GetComponent<Collider>().enabled = false;
        }
    }

    IEnumerator Levitate(GameObject player)
    {
        // Отримуємо посилання на твій скрипт руху
        PlayerMovement moveScript = player.GetComponent<PlayerMovement>();

        if (moveScript != null)
        {
            // 1. Вмикаємо стан польоту (це зупинить гравітацію в PlayerMovement)
            moveScript.isFlying = true;

            // 2. Піднімаємо гравця вгору
            // Використовуємо CharacterController.Move для коректного переміщення
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                // Тимчасово вимикаємо контролер, щоб "телепортувати" гравця вгору без перешкод
                cc.enabled = false;
                player.transform.position += Vector3.up * levitationHeight;
                cc.enabled = true;
            }

            // 3. Чекаємо 10 секунд
            yield return new WaitForSeconds(duration);

            // 4. Вимикаємо стан польоту (гравітація в PlayerMovement знову запрацює)
            moveScript.isFlying = false;
        }

        // Остаточно видаляємо об'єкт бустера
        Destroy(gameObject);
    }
}