using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] int enemyLinkCount = 0;
    [SerializeField] float enemyLinkSize = 0.25f;
    [SerializeField] GameObject enemyLinkPrefab;
    [SerializeField] float enemyAngleConstraint = 60f;
    [SerializeField] float enemyRotationSpeed = 2.5f;
    [SerializeField] float enemyExpansionSpeed = 0.025f;
    [SerializeField] Sprite enemyHeadSprite;

    [SerializeField] GameObject enemyBulletPrefab;
    [SerializeField] float enemyFireInterval = 1f;
    private float timer = 0f;
    private float forcedSpawnInterval = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= forcedSpawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
        else if (timer >= 1f)
        {
            if (Object.FindObjectsByType<EnemyManager>().Length == 0)
            {
                SpawnEnemy();
                timer = 0f;
            }
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemyObject = new GameObject("EnemyManager");
        EnemyManager enemy = enemyObject.AddComponent<EnemyManager>();
        enemy.Initialize(enemyLinkCount, enemyLinkSize, enemyLinkPrefab, enemyAngleConstraint, enemyRotationSpeed, enemyExpansionSpeed, enemyHeadSprite, enemyBulletPrefab, enemyFireInterval);
    }
}
