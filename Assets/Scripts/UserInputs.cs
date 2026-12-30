using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UserInputs : MonoBehaviour
{
    public static UserInputs Instance { get; private set; }

    public Vector2 RotateInput { get; set; }
    public bool IsHoldingRotate { get; private set; }
    private InputAction ConfirmAction;
    private InputAction RotateAction;
    private InputAction HoldRotateAction;
    private InputAction ExitAction;
    private bool isConfirmed;

    public static event Action PerformingRotation;

    private void Awake()
    {
        ConfirmAction = InputSystem.actions.FindAction("Confirm");
        RotateAction = InputSystem.actions.FindAction("Rotate");
        HoldRotateAction = InputSystem.actions.FindAction("HoldRotate");
        ExitAction = InputSystem.actions.FindAction("Exit");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        isConfirmed = false;
    }


    private void OnEnable()
    {
        ConfirmAction.performed += OnConfirmActionPerformed;
        RotateAction.performed += OnRotate;
        RotateAction.canceled += OnRotate;
        HoldRotateAction.performed += OnHoldRotate;
        HoldRotateAction.canceled += OnHoldRotate;
        ExitAction.performed += OnExit;
    }

    private void OnDisable()
    {
        ConfirmAction.performed -= OnConfirmActionPerformed;
        RotateAction.performed -= OnRotate;
        RotateAction.canceled -= OnRotate;
        HoldRotateAction.performed -= OnHoldRotate;
        HoldRotateAction.canceled -= OnHoldRotate;
        ExitAction.performed -= OnExit;
    }

    private void OnConfirmActionPerformed(InputAction.CallbackContext context)
    {
        if (isConfirmed || SceneManager.GetActiveScene().name != "SelectScreen") return;
        isConfirmed = true;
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

    private void OnExit(InputAction.CallbackContext context)
    {
        print("Exit");
        Application.Quit();
    }
}
