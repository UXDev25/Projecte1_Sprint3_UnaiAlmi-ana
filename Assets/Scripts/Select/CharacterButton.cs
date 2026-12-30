using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CharacterButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    protected Button button;
    public bool canInteract;
    [SerializeField]protected string buttonPressSfx = "btn_press";

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    protected void OnEnable()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    protected void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);
    }

    protected virtual void OnButtonClick()
    {
        UIAudioPlayer.UIEvent(canInteract ? buttonPressSfx : "ui_return");
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        UIAudioPlayer.UIEvent("btn_enter");
    }

    public virtual void OnSelect(BaseEventData eventData)
    {
        UIAudioPlayer.UIEvent("btn_enter");
    }
}