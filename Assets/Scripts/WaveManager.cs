using System.Collections;
using UnityEngine;

public partial class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints; // Має бути 6 точок

    private int waveIndex = 0; // Номер великої хвилі (1, 2, 3)
    private int aliveEnemies = 0;
    private bool waitingForClearance = false;

    private void Start()
    {
        if (spawnPoints.Length < 6)
        {
            Debug.LogError("Додай 6 точок спавну в інспекторі!");
            return;
        }
        StartCoroutine(MasterWaveRoutine());
    }

    IEnumerator MasterWaveRoutine()
    {
        // --- ХВИЛЯ 1 ---
        Debug.Log("Початок Хвилі 1");
        // Робимо 3 ітерації (волн) всередині Хвилі 1
        for (int i = 0; i < 3; i++)
        {
            SpawnEnemies(2, 1); // 2 точки, по 1 ворогу = 2 вороги
            yield return new WaitUntil(() => aliveEnemies <= 0);
            Debug.Log("Ітерацію 1." + (i + 1) + " зачищено!");
            yield return new WaitForSeconds(1f); // Пауза перед наступною ітерацією
        }

        // --- ХВИЛЯ 2 ---
        waveIndex = 1;
        Debug.Log("Початок Хвилі 2");
        for (int i = 0; i < 3; i++)
        {
            SpawnEnemies(4, 2); // 4 точки, по 2 вороги = 8 ворогів
            yield return new WaitUntil(() => aliveEnemies <= 0);
            Debug.Log("Ітерацію 2." + (i + 1) + " зачищено!");
            yield return new WaitForSeconds(1.5f);
        }

        // --- ХВИЛЯ 3 ---
        waveIndex = 2;
        Debug.Log("Початок Хвилі 3");
        for (int i = 0; i < 5; i++)
        {
            SpawnEnemies(6, 4); // 6 точок, по 4 вороги = 24 вороги
            yield return new WaitUntil(() => aliveEnemies <= 0);
            Debug.Log("Ітерацію 3." + (i + 1) + " зачищено!");
            yield return new WaitForSeconds(2f);
        }

        Debug.Log("ВСІ ХВИЛІ ПРОЙДЕНО!");
        if (GameManager.Instance != null) GameManager.Instance.Win();
    }

    void SpawnEnemies(int pointsCount, int enemiesPerPoint)
    {
        for (int i = 0; i < pointsCount; i++)
        {
            for (int j = 0; j < enemiesPerPoint; j++)
            {
                Instantiate(enemyPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
                aliveEnemies++;
            }
        }
    }

    public void EnemyDied()
    {
        aliveEnemies--;
    }
}