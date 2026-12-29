using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UserInputs : MonoBehaviour
{
    public static UserInputs Instance { get; private set; }

    public Vector2 RotateInput { get; set; }
    public bool IsHoldingRotate { get; private set; }
    private InputAction ConfirmAction;
    private InputAction RotateAction;
    private InputAction HoldRotateAction;

    public static event Action PerformingRotation;

    private void Awake()
    {
        ConfirmAction = InputSystem.actions.FindAction("Confirm");
        RotateAction = InputSystem.actions.FindAction("Rotate");
        HoldRotateAction = InputSystem.actions.FindAction("HoldRotate");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        ConfirmAction.performed += OnConfirmActionPerformed;
        RotateAction.performed += OnRotate;
        RotateAction.canceled += OnRotate;
        HoldRotateAction.performed += OnHoldRotate;
        HoldRotateAction.canceled += OnHoldRotate;
    }

    private void OnDisable()
    {
        ConfirmAction.performed -= OnConfirmActionPerformed;
        RotateAction.performed -= OnRotate;
        RotateAction.canceled -= OnRotate;
        HoldRotateAction.performed -= OnHoldRotate;
        HoldRotateAction.canceled -= OnHoldRotate;
    }

    private void OnConfirmActionPerformed(InputAction.CallbackContext context)
    {
        GameEvents.AllThingsSelected(); 
        UIAudioPlayer.UIEvent("btn_press");
    }

    private void OnHoldRotate(InputAction.CallbackContext context)
    {
        IsHoldingRotate = context.performed;
        PerformingRotation?.Invoke();
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        RotateInput = context.ReadValue<Vector2>();
    }

}
