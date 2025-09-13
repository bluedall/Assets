using UnityEngine;
public enum E_GameState { menu, inGame }
public class GameManager : Singleton<GameManager>
{
    public E_GameState GameState = E_GameState.menu;

    private void Start()
    {
        Application.targetFrameRate = 60;
    }
}
