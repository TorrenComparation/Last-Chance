
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnRadius = 10f;

    public void SpawnEnemy()
    {
        Vector3 randomPosition =
            transform.position +
            Random.insideUnitSphere * spawnRadius;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            randomPosition,
            out hit,
            spawnRadius,
            NavMesh.AllAreas))
        {
            GameObject enemy = Instantiate(
                enemyPrefab,
                hit.position,
                Quaternion.identity
            );

            MonsterAI ai = enemy.GetComponent<MonsterAI>();

            if (ai != null)
            {
                ai.player = player;
            }
        }
        else
        {
            Debug.LogWarning("Не удалось найти NavMesh для спавна!");
        }
    }
}
