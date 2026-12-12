using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CharacterButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private Button button;
    public bool canInteract;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        UIAudioPlayer.UIEvent(canInteract ? "btn_press" : "ui_return");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIAudioPlayer.UIEvent("btn_enter");
    }

    public void OnSelect(BaseEventData eventData)
    {
        UIAudioPlayer.UIEvent("btn_enter");
    }
}