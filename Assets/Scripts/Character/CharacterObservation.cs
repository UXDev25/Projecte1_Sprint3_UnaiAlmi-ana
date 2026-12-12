using UnityEngine;

public class CharacterObservation : MonoBehaviour
{
    [SerializeField] private float sensitivity = 100f;
    [SerializeField] private float rotationSpeed = 25f;
    private bool canRotate = true;

    private void Start()
    {
        canRotate = true;
    }

    void Update()
    {
        if (!ResetRotation()) return;
        if (!UserInputs.Instance.IsHoldingRotate) return;
        transform.Rotate(Vector3.up, UserInputs.Instance.RotateInput.x * sensitivity);
    }

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += DisableRotation;
    }

    private void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= DisableRotation;
    }

    void DisableRotation() => canRotate = false;

    bool ResetRotation()
    {
        if (canRotate) return true;
        if (transform.rotation == Quaternion.identity) return false;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, rotationSpeed * Time.deltaTime);
        return false;
    } 
}
