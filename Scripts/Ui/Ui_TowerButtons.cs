using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// this calss is responsable for all button of TowerSelection.
/// </summary>
public class Ui_TowerButtons : MonoBehaviour
{
    //image of all TowerSelect Button.
    public Image[] images;
    // this method will call on unity Event in Ui Button.
    public void Button_TowerSelect(int towerType)
    {
        Tower_Selector.Instance.TowerStateDefiner(towerType);
    }

    public void ResetColor()
    {
        foreach (var image in images)
        {
            image.color = Color.black;
        }

    }
}
