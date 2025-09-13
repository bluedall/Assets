using System.Collections.Generic;
using UnityEngine;
public class Tower_BulletObjectPooling : MonoBehaviour
{
    [SerializeField] private BulletPoolData bulletPoolData;
    [SerializeField] List<GameObject> bullets = new List<GameObject>();
    //[SerializeField] Transform poolParent;

    private void Awake()
    {
        foreach (var bullet in bullets)
        {
            bullet.transform.parent = null;
        }
    }

    public GameObject GetBullet(Vector3 spawnPos, Quaternion spawnRot)
    {
        foreach (var bullet in bullets)
        {
            if (!bullet.activeSelf)
            {
                bullet.SetActive(true);
                bullet.transform.SetPositionAndRotation(spawnPos, spawnRot);
                return bullet;
            }
        }
        return null;
    }
}
