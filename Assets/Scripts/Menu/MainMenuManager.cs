using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        TransitionManager.Instance.LoadGameScene();
    }

    public void ExitGame()
    {
        TransitionManager.Instance.ExitGame();
    }
}
