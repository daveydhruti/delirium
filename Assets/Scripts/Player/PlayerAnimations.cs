using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public GameObject FPSCam;
    private CinemachineInputOverride CineController;
    private Animator animator;

    public float maxVerticalAngle = 45f; 

    private Quaternion initialLocalRotation;
    void Awake(){
        CineController = FPSCam.GetComponent<CinemachineInputOverride>();
        animator = GetComponent<Animator>();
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
    public void playInteractionAnim(){
        animator.SetTrigger("Pick");
    }
    public bool isHoldingLazer(){
        return animator.GetBool("GunHolding");
    }
    public void setHoldingLazer(bool val){
        animator.SetBool("GunHolding",val);
    }
}
