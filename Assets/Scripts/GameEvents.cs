using System; 
using UnityEngine;

public static class GameEvents
{
    public static event Action OnAllThingsSelected;
    public static event Action OnLoadBattleFailed;
    public static event Action<SkinData[]> OnOpenSkinList;
    public static event Action OnCloseSkinList;
    public static event Action OnFullySkinListClosed;

    public static void AllThingsSelected()
    {
        OnAllThingsSelected?.Invoke();
    }
    

    // -- Skin List Events
    public static void OpenSkinList(SkinData[] skinList)
    {
        OnOpenSkinList?.Invoke(skinList);
    }

    public static void CloseSkinList()
    {
        OnCloseSkinList?.Invoke();
    }
    public static void FullySkinListClosed()
    {
        OnFullySkinListClosed?.Invoke();
    }
    public static void LoadBattleFailed()
    {
        OnLoadBattleFailed?.Invoke();
    }
}