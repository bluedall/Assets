using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    [SerializeField] EnemyData enemyData;
    [SerializeField] float health;
    private void OnEnable()
    {
        health = enemyData.Health;
    }
    public void Damage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            death();
        }
    }
    void death()
    {
        //play sound.
        //play particle.
        gameObject.SetActive(false);
    }
}
