using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class SkinList : MonoBehaviour
{
    private readonly int closeTriggerHash = Animator.StringToHash("Close");

    private Character selectedCharacter;
    [SerializeField] private GameObject skinListPanel;
    [SerializeField] private TextMeshProUGUI skinNameText;
    private Animator skinListAnimator;
    private bool isClosing;
    private bool isOpen;

    private void Start()
    {
        isClosing = false;
        skinListPanel.SetActive(false);
        skinListAnimator = skinListPanel.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        GameEvents.OnOpenSkinList += OpenSkinList;
        GameEvents.OnCloseSkinList += CloseSkinList;
        GameEvents.OnAllThingsSelected += CloseSkinList;
        GameEvents.OnFullySkinListClosed += AnimCloseSkinList;
    }

    private void OnDisable()
    {
        GameEvents.OnOpenSkinList -= OpenSkinList;
        GameEvents.OnCloseSkinList -= CloseSkinList;
        GameEvents.OnAllThingsSelected -= CloseSkinList;
        GameEvents.OnFullySkinListClosed -= AnimCloseSkinList;
    }

    void OpenSkinList(SkinData[] skinList)
    {
        if (isClosing) return;
        selectedCharacter = skinList[0].Character;

        if (isOpen)
        {
            CloseSkinList();
            return;
        }
        UIAudioPlayer.UIEvent("ui_open");
        skinListPanel.SetActive(true);
        skinListAnimator.ResetTrigger(closeTriggerHash);
        isOpen = true;
        foreach (SkinData skin in skinList)
        {
            SkinButton button = Instantiate(skin.skinButtonPrefab, skinListPanel.transform).GetComponent<SkinButton>();
            button.SelectedCharacter = selectedCharacter;
            button.SkinPrefabName = skin.skinPrefab.name;
            button.ButtonImage = skin.skinImage;
            button.SkinNameText = skinNameText;
        }
    }

    void CloseSkinList() 
    {
        if (!isOpen || isClosing) return;
        isClosing = true;
        skinListAnimator.SetTrigger(closeTriggerHash);
        UIAudioPlayer.UIEvent("ui_return");
    } 

    public void AnimCloseSkinList() 
    {
        foreach (Transform child in skinListPanel.transform)
        {
            if (child.gameObject.GetComponent<SkinButton>() != null)
            {
                Destroy(child.gameObject);
            }
        }
        skinListPanel.SetActive(false);
        isClosing = false;
        isOpen = false;
    } 
}
