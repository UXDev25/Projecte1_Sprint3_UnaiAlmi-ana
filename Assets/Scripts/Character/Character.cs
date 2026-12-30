using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private SkinData[] skinlist;
    [SerializeField] private GameObject skinButtonPrefab;
    public GameObject CurrentSkin { get; private set; }
    public SkinData CurrentSkinData { get; private set; }


    [Header("Character Sounds")]
    [SerializeField] private AudioClip startVoiceline;

    void Start()
    {
        foreach (SkinData skin in skinlist)
        {
            skin.Character = this;
            skin.skinButtonPrefab = skinButtonPrefab;
        }
        print(skinlist[0].skinPrefab.name);
        CurrentSkin = transform.GetChild(0).Find(skinlist[0].skinPrefab.name).gameObject;
        CurrentSkin.SetActive(true);
    }

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += OnAllThingsSelected;
        GameEvents.OnLoadBattleFailed += OnLoadBattleFailed;
    }

    void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= OnAllThingsSelected;
        GameEvents.OnLoadBattleFailed -= OnLoadBattleFailed;
    }


    public void SelectCharacter() => GameEvents.OpenSkinList(skinlist);

    private void OnLoadBattleFailed() => StartCoroutine(StartDestroyRoutine());
    private IEnumerator StartDestroyRoutine() 
    {
        yield return new WaitForSeconds(GameManager.Instance.JotaroDespawnSeconds);
        Destroy(gameObject);
    }

    private void OnAllThingsSelected() 
    {
        AudioManager.Instance.PlaySound(startVoiceline);
        DontDestroyOnLoad(this);
    } 

    public void SelectSkin(string skinPrefabName)
    {
        GameObject foundSkin = transform.GetChild(0).Find(skinPrefabName).gameObject;
        if (foundSkin.name == CurrentSkin.name) return;
        CurrentSkin.SetActive(false);
        CurrentSkin = foundSkin;
        CurrentSkin.SetActive(true);
        CurrentSkinData = skinlist.Where(skin => skin.skinPrefab.name == foundSkin.name).FirstOrDefault();
    }
}
