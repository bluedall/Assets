using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_DifficaltyDropdown : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private EnemySpawner enemySpawner;

    private void Start()
    {
        dropdown.onValueChanged.AddListener(OnDropdownChanged);

        
        enemySpawner.SetDifficulty(DifficultyLevel.Easy);
        dropdown.value = 0; // Easy
    }

    public void OnDropdownChanged(int index)
    {
        switch (index)
        {
            case 0: enemySpawner.SetDifficulty(DifficultyLevel.Easy); break;
            case 1: enemySpawner.SetDifficulty(DifficultyLevel.Normal); break;
            case 2: enemySpawner.SetDifficulty(DifficultyLevel.Hard); break;
        }
    }
}
