using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    bool hasClickedStart = false;

    private void Start()
    {
        hasClickedStart = false;
    }
    public void StartGame()
    {
        if (hasClickedStart) return;
        print("Starting game...");
        hasClickedStart = true;
        TransitionManager.Instance.LoadGameScene();
    }
}
