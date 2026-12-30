using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraResolution : MonoBehaviour
{
    [SerializeField] private Vector2 aspect = new Vector2(16, 9);
    private Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void Update()
    {
        float scale = ((float)Screen.width / Screen.height) / (aspect.x / aspect.y);

        cam.rect = scale < 1f
            ? new Rect(0f, (1f - scale) / 2f, 1f, scale)              
            : new Rect((1f - 1f / scale) / 2f, 0f, 1f / scale, 1f);   
    }
}
