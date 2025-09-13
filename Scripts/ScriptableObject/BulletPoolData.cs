using UnityEngine;
[CreateAssetMenu(menuName = "ScriptableObject/BulletPool Data")]
public class BulletPoolData : ScriptableObject
{
    public GameObject Prefab;
    public int PoolSize = 10;
    public bool ExpandIfEmpty = true;
}
