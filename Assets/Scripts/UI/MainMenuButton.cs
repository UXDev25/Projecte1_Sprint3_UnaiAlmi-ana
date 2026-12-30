using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuButton : CharacterButton
{
    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    protected override void OnButtonClick()
    {
        UIAudioPlayer.UIEvent(canInteract ? buttonPressSfx : "ui_return");
        anim.SetTrigger("Started");
        TransitionManager.Instance.LoadGameScene();
        button.interactable = false;
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        return;
    }

    public override void OnSelect(BaseEventData eventData)
    {
        return;
    }
}
