using System.Runtime.CompilerServices;
using UnityEngine;

public class SkinList : MonoBehaviour
{
    private readonly int closeTriggerHash = Animator.StringToHash("Close");

    private Character selectedCharacter;
    [SerializeField] private GameObject skinListPanel;
    private Animator skinListAnimator;

    private void Start()
    {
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
        skinListPanel.SetActive(true);
        selectedCharacter = skinList[0].Character;

        foreach (SkinData skin in skinList)
        {
            SkinButton button = Instantiate(skin.skinButtonPrefab, skinListPanel.transform).GetComponent<SkinButton>();
            button.SelectedCharacter = selectedCharacter;
            button.SkinPrefabName = skin.skinPrefab.name;
            button.ButtonImage = skin.skinImage;
        }
    }

    void CloseSkinList() => skinListAnimator.SetTrigger(closeTriggerHash);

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
    } 
}
