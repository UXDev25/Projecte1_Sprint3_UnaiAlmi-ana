using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SkinButton : MonoBehaviour
{

    private readonly int closeTriggerHash = Animator.StringToHash("Close");

    public Character SelectedCharacter { get; set; }
    public string SkinPrefabName { get; set; }
    public Sprite ButtonImage { get; set; }
    public TextMeshProUGUI SkinNameText { get; set; }
    private Button button;
    private Animator animator;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        button.image.sprite = ButtonImage;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClick);
        GameEvents.OnCloseSkinList += ClosePanelAnimation;
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);
        GameEvents.OnCloseSkinList -= ClosePanelAnimation;
    }

    public void ClosePanelAnimation() => animator.SetTrigger(closeTriggerHash);

    private void OnButtonClick()
    {
        UIAudioPlayer.UIEvent("btn_enter");
        SelectedCharacter.SelectSkin(SkinPrefabName);
        SkinNameText.text = SelectedCharacter.CurrentSkinData.skinName ?? "Part 4";
    }
}
