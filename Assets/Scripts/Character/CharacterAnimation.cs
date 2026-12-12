using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    private readonly int HasBeenSelectedHash = Animator.StringToHash("HasBeenSelected");
    private Animator animator;

    private void Start()
    {
        animator = transform.GetChild(0).GetComponent<Animator>();
    }

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += OnAllThingsSelected;
    }

    void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= OnAllThingsSelected;
    }

    private void OnAllThingsSelected()
    {
        animator.SetTrigger(HasBeenSelectedHash);
    }
}
