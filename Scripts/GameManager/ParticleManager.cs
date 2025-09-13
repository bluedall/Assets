using UnityEngine;

public class ParticleManager : Singleton<ParticleManager>
{
    [SerializeField] ParticleSystem Particle_EnemyDamage;
    [SerializeField] Transform transform_EnemyDamage;
    public void Play_EnemyDamage(Vector3 pos)
    {
        transform_EnemyDamage.position = pos;
        Particle_EnemyDamage.Play();
    }
    [Space(5)]
    [SerializeField] ParticleSystem Particle_TowerFire;
    [SerializeField] Transform transform_TowerFire;
    public void Play_TowerFire(Vector3 pos, Quaternion quaternion)
    {
        transform_TowerFire.SetPositionAndRotation(pos, quaternion);
        Particle_TowerFire.Play();
    }
}
