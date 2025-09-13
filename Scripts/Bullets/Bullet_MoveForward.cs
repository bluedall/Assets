using UnityEngine;

public class Bullet_MoveForward : MonoBehaviour
{
    float timer;
    [SerializeField] BulletData bulletData;
    void OnEnable()
    {
        timer = 0;
    }
    void Update()
    {
        MoveForward();
        lifetime();
    }


 
    void MoveForward()
    {
        transform.Translate(Vector3.forward * bulletData.Speed * Time.deltaTime, Space.Self);


    }
    void lifetime()
    {
        timer += Time.deltaTime;
        if (timer > bulletData.LifeTime)
        {
            gameObject.SetActive(false);
        }
    }
}

