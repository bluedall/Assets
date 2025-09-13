using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyPoolConfig
{
    public EnemyType type;
    public GameObject prefab;
    public int poolSize = 5;
    public bool expandIfEmpty = true; // اگر تمام آبجکت‌ها فعال بودند، آیا اجازه ساخت بیشتر هست؟
}
public class EnemyObjectPooling : MonoBehaviour
{
    [SerializeField] private EnemyPoolConfig[] enemyConfigs;
    private Dictionary<EnemyType, List<GameObject>> poolMap = new Dictionary<EnemyType, List<GameObject>>();
    private Dictionary<EnemyType, GameObject> prefabMap = new Dictionary<EnemyType, GameObject>();
    [SerializeField] private Transform poolParent;

    private void Awake()
    {
        if (poolParent == null)
        {
            poolParent = new GameObject("EnemyPool").transform;
            poolParent.SetParent(transform, false);
        }

        foreach (var config in enemyConfigs)
        {
            if (config.prefab == null)
            {
                Debug.LogWarning($"EnemyPoolConfig for {config.type} has no prefab assigned.");
                continue;
            }

            prefabMap[config.type] = config.prefab;

            var list = new List<GameObject>();
            for (int i = 0; i < Mathf.Max(0, config.poolSize); i++)
            {
                GameObject go = Instantiate(config.prefab, poolParent);
                go.SetActive(false);
                list.Add(go);
            }
            poolMap[config.type] = list;
        }
    }

    // دریافت دشمن از پول بر اساس نوع — موقعیت را هم تنظیم می‌کند ولی فعال‌سازی را به caller می‌سپارد
    public GameObject GetEnemy(EnemyType type, Vector3 spawnPosition)
    {
        if (!poolMap.ContainsKey(type))
        {
            Debug.LogWarning($"No pool for type {type}");
            return InstantiateFallback(type, spawnPosition);
        }

        var list = poolMap[type];
        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].activeSelf)
            {
                var e = list[i];
                e.transform.position = spawnPosition;
                return e;
            }
        }

        // هیچ آبجکت غیرفعالی نبود -> بررسی توسعه پوول
        var cfg = System.Array.Find(enemyConfigs, c => c.type == type);
        if (cfg != null && cfg.expandIfEmpty)
        {
            GameObject go = Instantiate(cfg.prefab, poolParent);
            go.SetActive(false);
            go.transform.position = spawnPosition;
            list.Add(go);
            return go;
        }

        Debug.LogWarning($"No available enemies of type {type} in pool and expansion disabled.");
        return null;
    }

    private GameObject InstantiateFallback(EnemyType type, Vector3 pos)
    {
        if (prefabMap.ContainsKey(type))
        {
            var f = Instantiate(prefabMap[type], poolParent);
            f.SetActive(false);
            f.transform.position = pos;
            return f;
        }
        return null;
    }

}
