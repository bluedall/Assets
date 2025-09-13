using UnityEngine;

public enum E_PlayerState { idle, SelectPredefinedGrids }
public class Player_State : Singleton<Player_State>
{
    public E_PlayerState PlayerState = E_PlayerState.idle;
}
