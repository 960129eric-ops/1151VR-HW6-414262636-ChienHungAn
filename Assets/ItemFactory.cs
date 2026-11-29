using UnityEngine;

public enum GameDifficulty
{
    Easy,
    Hard
}

public class ItemFactory : MonoBehaviour
{
    [SerializeField] private GameObject applePrefab;
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private Transform[] gridCenters;
    [SerializeField] private float spawnHeight = 10f;
    [SerializeField] private float interval = 1.0f;
    [SerializeField] private float speed = 6f;
    [SerializeField, Range(0f, 1f)] private float bombRate = 0.3f;

    [Header("Difficulty Settings")]
    [SerializeField] private float easySpeed = 5f;
    [SerializeField] private float easyInterval = 1.2f;
    [SerializeField] private float hardSpeed = 10.5f;
    [SerializeField] private float hardInterval = 0.6f;

    private float timer;
    private bool isSpawning = true;

    private void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    public void SetDifficulty(GameDifficulty difficulty)
    {
        if (difficulty == GameDifficulty.Easy)
        {
            speed = easySpeed;
            interval = easyInterval;
        }
        else
        {
            speed = hardSpeed;
            interval = hardInterval;
        }
    }

    private void SpawnItem()
    {
        if (applePrefab == null || bombPrefab == null) return;

        Vector3 basePos = Vector3.zero;
        if (gridCenters != null && gridCenters.Length > 0)
        {
            int index = Random.Range(0, gridCenters.Length);
            basePos = gridCenters[index].position;
        }

        Vector3 spawnPos = new Vector3(basePos.x, spawnHeight, basePos.z);
        bool spawnBomb = Random.value < bombRate;
        GameObject prefabToSpawn = spawnBomb ? bombPrefab : applePrefab;

        GameObject instance = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        FallingItem item = instance.GetComponent<FallingItem>();
        if (item != null)
        {
            item.SetSpeed(speed);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void StartSpawning()
    {
        isSpawning = true;
    }
}