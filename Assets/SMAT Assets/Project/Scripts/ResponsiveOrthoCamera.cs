using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ResponsiveOrthoCamera : MonoBehaviour
{
    [Tooltip("Желаемая ширина видимой области в мировых единицах")]
    [SerializeField] private float targetWidth = 16f;

    private Camera cam;
    private float lastScreenRatio;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (!cam.orthographic)
            Debug.LogWarning("Этот скрипт предназначен для ортографической камеры!");

        lastScreenRatio = (float)Screen.width / Screen.height;
        AdjustSize();
    }

    private void Update()
    {
        float currentRatio = (float)Screen.width / Screen.height;
        if (!Mathf.Approximately(currentRatio, lastScreenRatio))
        {
            lastScreenRatio = currentRatio;
            AdjustSize();
        }
    }

    private void AdjustSize()
    {
        // При изменении соотношения сторон меняем orthographicSize,
        // чтобы ширина осталась примерно равной targetWidth
        cam.orthographicSize = (targetWidth / lastScreenRatio) * 0.5f;
    }
}
