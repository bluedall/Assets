using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyObjectPooling enemyPool;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameDifficultySettings[] difficulties;
    [SerializeField] private EnemySpawnRule[] spawnRules;

    private DifficultyLevel currentDifficulty = DifficultyLevel.Easy;
    private float _spawnInterval = 2f;
    private Coroutine _spawnRoutine;
    private GameDifficultySettings currentDifficultySettings;

    private void Start()
    {
        if (difficulties != null && difficulties.Length > 0)
        {
            SetDifficulty(difficulties[0].level);
        }
    }

    public void SetDifficulty(DifficultyLevel level)
    {
        currentDifficulty = level;
        currentDifficultySettings = System.Array.Find(difficulties, d => d.level == level);
        if (currentDifficultySettings != null)
            _spawnInterval = Mathf.Max(0.05f, currentDifficultySettings.spawnTime);

        if (_spawnRoutine != null)
            StopCoroutine(_spawnRoutine);

        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            int spawnCount = 1;
            if (currentDifficultySettings != null) spawnCount = Mathf.Max(1, currentDifficultySettings.spawnCount);

            for (int i = 0; i < spawnCount; i++)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points assigned on EnemySpawner.");
            return;
        }

        Transform pos = spawnPoints[Random.Range(0, spawnPoints.Length)];
        EnemyType chosen = ChooseEnemyTypeByWeight();
        GameObject enemy = enemyPool.GetEnemy(chosen, pos.position);

        if (enemy != null)
        {
            enemy.transform.position = pos.position;
            enemy.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"Failed to get enemy of type {chosen} from pool.");
        }
    }

    private EnemyType ChooseEnemyTypeByWeight()
    {
        if (spawnRules == null || spawnRules.Length == 0)
        {
            Debug.LogWarning("No spawn rules configured, falling back to first EnemyType.");
            return EnemyType.Fast;
        }

        int total = 0;
        int[] weights = new int[spawnRules.Length];
        for (int i = 0; i < spawnRules.Length; i++)
        {
            int w = spawnRules[i].GetWeight(currentDifficulty);
            weights[i] = Mathf.Max(0, w);
            total += weights[i];
        }

        if (total <= 0)
        {
            // همه وزن‌ها صفر بودند -> برگردون اولین نوع
            return spawnRules[0].type;
        }

        int rnd = Random.Range(0, total);
        int acc = 0;
        for (int i = 0; i < spawnRules.Length; i++)
        {
            acc += weights[i];
            if (rnd < acc) return spawnRules[i].type;
        }

        return spawnRules[spawnRules.Length - 1].type;
    }
}
[System.Serializable]
public class EnemySpawnRule
{
    public EnemyType type;
    public int weightEasy = 1;
    public int weightNormal = 1;
    public int weightHard = 1;

    public int GetWeight(DifficultyLevel level)
    {
        switch (level)
        {
            case DifficultyLevel.Easy: return Mathf.Max(0, weightEasy);
            case DifficultyLevel.Normal: return Mathf.Max(0, weightNormal);
            case DifficultyLevel.Hard: return Mathf.Max(0, weightHard);
        }
        return 1;
    }
}