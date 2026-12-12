using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private GameObject idleCam;
    [SerializeField] private GameObject poseCam;

    void Start()
    {
        idleCam.SetActive(true);
        poseCam.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += ActivateCamAnimation;
    }
    
    private void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= ActivateCamAnimation;
    }

    private void ActivateCamAnimation()
    {
        idleCam.SetActive(false);
        poseCam.SetActive(true);
    }
}


