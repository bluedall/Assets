using System;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Tower_AimAndShoot : MonoBehaviour
{
    [SerializeField] TowerData data;
    [SerializeField] Tower_BulletObjectPooling bulletPool;
    [SerializeField] Transform spawnPos;
    [SerializeField] Transform towerHead;
    float fireCooldown;
    [SerializeField] float rotationSpeed;
    [SerializeField] Transform target;
    [SerializeField] Animator animator;

    private void Update()
    {

        FindNearestEnemy();
        if (target == null)
            return;
        aim(target);
        shoot();
    }

    GameObject[] enemies;
    float distance;
    void FindNearestEnemy()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float minDist = Mathf.Infinity;

        foreach (var enemy in enemies)
        {
            if (!enemy.activeSelf) continue;
            distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < data.Range && distance < minDist)
            {
                target = enemy.transform;
                minDist = distance;
            }
        }
    }
    float shootDistance;
    void shoot()
    {
        fireCooldown -= Time.deltaTime;
        if (fireCooldown <= 0f)
        {
            shootDistance = Vector3.Distance(transform.position, target.transform.position);
            if (target.gameObject.activeSelf
                && shootDistance <= data.Range
                /*&& angle > 5*/)
            {
                bulletPool.GetBullet(spawnPos.position, towerHead.rotation);
                animator.SetTrigger("Fire");
                ParticleManager.Instance.Play_TowerFire(spawnPos.position, towerHead.rotation);
                fireCooldown = data.FireRate;
            }
        }

    }
    Vector3 directionToTarget;
    void aim(Transform target)
    {
        if (target.gameObject.activeSelf == false)
            return;

        directionToTarget = target.position - transform.position;

        if (directionToTarget == Vector3.zero)
            return;

        towerHead.LookAt(target);
    }


    #region visual Debuging
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, data.Range);
    }
    #endregion
}

