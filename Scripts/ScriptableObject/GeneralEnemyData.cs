using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/EnemyGeneral Data")]
public class GeneralEnemyData : ScriptableObject
{
    //This field specifies that the enemy will be deactivated after reaching this distance threshold from the destination.
    public float Distance=2;


}
