using UnityEngine;
using System.Collections;

public class RandomPrefabSpawnerAndMover : MonoBehaviour
{

    
    public GameObject prefabToSpawn;

    
    public int numberOfCopies = 10;


    public Vector3 areaSize = new Vector3(10f, 0f, 10f);


    public float moveSpeed = 3f;


    public Vector2 pauseDurationRange = new Vector2(0.5f, 2f);


    public bool rotateTowardDestination = true;

    void Start()
    {
        SpawnAndMovePrefabs();
    }

    public void SpawnAndMovePrefabs()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogWarning("Please assign a Prefab to Spawn in the inspector!");
            return;
        }

        for (int i = 0; i < numberOfCopies; i++)
        {
            Vector3 startPosition = GetRandomPointInBounds();
            GameObject newObject = Instantiate(prefabToSpawn, startPosition, Quaternion.identity, transform);

            // Attach a helper component to manage each object's continuous motion independently
            RandomWanderer wanderer = newObject.AddComponent<RandomWanderer>();
            wanderer.Initialize(this);
        }
    }

    public Vector3 GetRandomPointInBounds()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
            Random.Range(-areaSize.y / 2f, areaSize.y / 2f),
            Random.Range(-areaSize.z / 2f, areaSize.z / 2f)
        );

        return transform.position + randomOffset;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawCube(transform.position, areaSize);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, areaSize);
    }
}

// Helper component that handles individual continuous movement back and forth
public class RandomWanderer : MonoBehaviour
{
    private RandomPrefabSpawnerAndMover spawner;

    public void Initialize(RandomPrefabSpawnerAndMover parentSpawner)
    {
        spawner = parentSpawner;
        StartCoroutine(WanderRoutine());
    }

    private IEnumerator WanderRoutine()
    {
        while (true)
        {
            Vector3 targetPosition = spawner.GetRandomPointInBounds();

            // Move toward destination
            while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    spawner.moveSpeed * Time.deltaTime
                );

                if (spawner.rotateTowardDestination)
                {
                    Vector3 direction = (targetPosition - transform.position).normalized;
                    if (direction != Vector3.zero)
                    {
                        Quaternion targetRotation = Quaternion.LookRotation(direction);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
                    }
                }

                yield return null;
            }

            // Pause briefly before picking the next target point
            float pauseTime = Random.Range(spawner.pauseDurationRange.x, spawner.pauseDurationRange.y);
            yield return new WaitForSeconds(pauseTime);
        }
    }
}


