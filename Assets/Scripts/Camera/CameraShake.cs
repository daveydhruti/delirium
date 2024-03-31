using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private float shakeAmount = 0.05f;
    private float shakeSpeed = 50f;

    private Vector3 originalPosition;

    public bool shake = false;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        if (!shake) return;
        // Shake the camera rapidly
        Vector3 shakeOffset = new Vector3(
            Mathf.Sin(Time.time * shakeSpeed) * shakeAmount,
            Mathf.Cos(Time.time * shakeSpeed * 1.2f) * shakeAmount,
            Mathf.Sin(Time.time * shakeSpeed * 0.8f) * shakeAmount
        );

        transform.localPosition = originalPosition + shakeOffset;
    }
}
