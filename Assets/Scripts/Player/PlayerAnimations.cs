using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public GameObject FPSCam;
    private CinemachineInputOverride CineController;

    public float maxVerticalAngle = 45f; 

    private Quaternion initialRotation;

    void Start()
    {
        CineController = FPSCam.gameObject.GetComponent<CinemachineInputOverride>();
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        
        Quaternion horizontalRotation = Quaternion.Euler(0, CineController.RawOrientation.eulerAngles.y, 0);

        
        float verticalAngle = FPSCam.transform.localEulerAngles.x;
        
        if (verticalAngle > 180)
        {
            verticalAngle -= 360;
        }
        
        verticalAngle = Mathf.Clamp(verticalAngle, -maxVerticalAngle, maxVerticalAngle);

        
        Quaternion verticalRotation = Quaternion.Euler(verticalAngle, 0, 0);

        
        transform.localRotation = initialRotation * horizontalRotation * verticalRotation;
    }
}