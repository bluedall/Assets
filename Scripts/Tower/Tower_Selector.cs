public enum E_TowerState { none, one, two, three, four, five }
public class Tower_Selector : Singleton<Tower_Selector>
{
    public E_TowerState TowerState { get; private set; } = E_TowerState.none;
    public void TowerStateDefiner(int towerType)
    {
        Player_State.Instance.PlayerState = E_PlayerState.SelectPredefinedGrids;
        TowerState = (E_TowerState)towerType;
    }
}
