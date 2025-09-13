using UnityEngine;
/// <summary>
/// this class is responsible for instantiate Tower based on TowerState.
/// </summary>
public class Player_TowerSpawner : Singleton<Player_TowerSpawner>
{
    [Header("ScriptableObject")]
    [SerializeField] TowerPrefabsData towerPrefabData;
    [Space(8)]
    [SerializeField] Player_GridDetection player_GridDetection;
    Ui_TowerButtons ui_TowerButtons;
    RaycastHit hit;
    private void Start()
    {
        ui_TowerButtons = FindAnyObjectByType<Ui_TowerButtons>();
    }
    private void Update()
    {
        if (Player_State.Instance.PlayerState == E_PlayerState.SelectPredefinedGrids)
        {
            if (player_GridDetection.RayToDetectGrid(ref hit))
            {

                towerSpawner(hit.transform.position);

            }
        }
    }
    void towerSpawner(Vector3 spawnPosition)
    {
        if (Input.GetMouseButtonDown(0) == true)
        {
            var state = Tower_Selector.Instance.TowerState;
            int index = (int)state;

            if (index == 0 || index > towerPrefabData.towerPrefabs.Length)
            {
                Debug.LogWarning("No valid tower selected!");
                return;
            }

            Instantiate(towerPrefabData.towerPrefabs[index - 1], spawnPosition, Quaternion.identity);
            hit.transform.GetComponent<Grid_Info>().isOccupied = true;
            ui_TowerButtons.ResetColor();
            Player_State.Instance.PlayerState = E_PlayerState.idle;
        }

    }

}
