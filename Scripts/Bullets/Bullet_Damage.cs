using UnityEngine;

public class Bullet_Damage : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        ParticleManager.Instance.Play_EnemyDamage(transform.position);
        other.GetComponent<Enemy_Health>().Damage(1);
        gameObject.SetActive(false);
    }

}
