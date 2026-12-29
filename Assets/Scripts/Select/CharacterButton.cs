using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CharacterButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private Button button;
    public bool canInteract;
    [SerializeField] private bool isStartButton = false;
    private string buttonPressSfx = "btn_press";

    private void Awake()
    {
        button = GetComponent<Button>();
        buttonPressSfx = isStartButton ? "btn_startgame" : "btn_press";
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
        UIAudioPlayer.UIEvent(canInteract ? buttonPressSfx : "ui_return");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isStartButton) UIAudioPlayer.UIEvent("btn_enter");
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!isStartButton) UIAudioPlayer.UIEvent("btn_enter");
    }
}