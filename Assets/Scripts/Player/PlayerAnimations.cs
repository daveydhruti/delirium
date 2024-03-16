using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public GameObject FPSCam;
    private CinemachineInputOverride CineController;

    public float maxVerticalAngle = 45f; 

    private Quaternion initialLocalRotation;

    void Start(){
        CineController = FPSCam.GetComponent<CinemachineInputOverride>();
        initialLocalRotation = transform.localRotation; 
    }

    void Update(){ 
        Quaternion horizontalRotation = Quaternion.Euler(0, CineController.RawOrientation.eulerAngles.y, 0);
        transform.rotation = horizontalRotation;
        float verticalAngle = FPSCam.transform.localEulerAngles.x;
        if (verticalAngle > 180){
            verticalAngle -= 360;
        }
        verticalAngle = Mathf.Clamp(verticalAngle, -maxVerticalAngle, maxVerticalAngle);
        transform.localRotation = Quaternion.Euler(verticalAngle, initialLocalRotation.eulerAngles.y, initialLocalRotation.eulerAngles.z);
    }
}