using UnityEngine;

public class SkinPanelClose : MonoBehaviour
{
    public void CloseSkinList()
    {
        GameEvents.FullySkinListClosed();
    }
}
