using System;
using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private SkinData[] skinlist;
    [SerializeField] private GameObject skinButtonPrefab;

    private bool isSkinPanelOpen = false;

    private GameObject currentSkin;

    void Start() 
    {
        foreach (SkinData skin in skinlist)
        {
            skin.Character = this;
            skin.skinButtonPrefab = skinButtonPrefab;
        }
        print(skinlist[0].skinPrefab.name);
        currentSkin = transform.GetChild(0).Find(skinlist[0].skinPrefab.name).gameObject;
        currentSkin.SetActive(true);
        isSkinPanelOpen = false;
    }

    public void SelectCharacter()
    {
        isSkinPanelOpen = !isSkinPanelOpen;
        if (isSkinPanelOpen)
        {
            GameEvents.OpenSkinList(skinlist);
        }
        else 
        {
            GameEvents.CloseSkinList();
        } 
    }

    public void SelectSkin(string skinPrefabName)
    {
        GameObject foundSkin = transform.GetChild(0).Find(skinPrefabName).gameObject;
        if (foundSkin.name == currentSkin.name) return;
        currentSkin.SetActive(false);
        currentSkin = foundSkin;
        currentSkin.SetActive(true);
    }

    public void GenerateSkinList() 
    {
        GameEvents.OpenSkinList(skinlist);
    }
}
