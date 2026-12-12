using System;
using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private SkinData[] skinlist;
    [SerializeField] private GameObject skinButtonPrefab;

    [Header("Character Sounds")]
    [SerializeField] private AudioClip startVoiceline;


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
    }

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += OnAllThingsSelected;
    }

    void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= OnAllThingsSelected;
    }


    public void SelectCharacter()
    {
        GameEvents.OpenSkinList(skinlist);
    }

    private void OnAllThingsSelected() => AudioManager.Instance.PlaySound(startVoiceline);

    public void SelectSkin(string skinPrefabName)
    {
        GameObject foundSkin = transform.GetChild(0).Find(skinPrefabName).gameObject;
        if (foundSkin.name == currentSkin.name) return;
        currentSkin.SetActive(false);
        currentSkin = foundSkin;
        currentSkin.SetActive(true);
    }
}
