using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float stopDistance = 1.8f;

    void Update()
    {
        if (player == null)
        {

            var P = GameObject.Find("Player");
            player = P.transform;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > stopDistance)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            dir.y = 0f;

            transform.position += dir * speed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}