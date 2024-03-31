using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private InputManager inputManager;
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    private float playerSpeed;
    private float jumpHeight = 1.0f;
    private float gravityValue = -9.81f;
    private float startHeight;
    private Vector3 startCenter;
    private Transform camTransform;
    private float cameraTargetOriginalYOffset;
    private float currentCrouchFactor = 1.0f;
    private float targetCrouchFactor;
    private float crouchTransitionVelocity;
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float crouchSpeed = 1.0f;
    [SerializeField] private float walkSpeed = 10.0f;
    [SerializeField] private float sprintSpeed = 25.0f;
    [SerializeField] private float smoothTime = 0.3f;
    [SerializeField] private GameObject cameraTarget;
    private GameManager gameManager;


    private void Awake()
    {
        if(GameObject.Find("GameManager")){
            gameManager = GetComponent<GameManager>();
        }
        cameraTarget = GameObject.FindGameObjectWithTag("PlayerCamTarget");
    }
    private void Start(){
        controller = GetComponent<CharacterController>();
        inputManager = GetComponent<InputManager>();
        camTransform = Camera.main.transform;
        playerSpeed = walkSpeed;
        startHeight = controller.height;
        startCenter = controller.center;
        if (cameraTarget != null) cameraTargetOriginalYOffset = cameraTarget.transform.localPosition.y;
    
    }
    void Update(){
        if (gameManager && gameManager.gameOver) return;
        
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0) playerVelocity.y = 0f;
        Vector2 move = inputManager.getMove();
        Vector3 moveAmount = new Vector3(move.x,0.0f,move.y);
        moveAmount = camTransform.forward * moveAmount.z + camTransform.right * moveAmount.x;
        moveAmount.y = 0.0f;
        controller.Move(moveAmount * Time.deltaTime * playerSpeed);
        handleCrouch();
        handleSprint();
        handleJump();
    }
    private void handleSprint(){
        if(groundedPlayer && inputManager.isSprint()) playerSpeed = sprintSpeed;
        
        if(groundedPlayer && !inputManager.isSprint()) playerSpeed = walkSpeed;
    }
    private void handleJump(){
        if (inputManager.isJump() && groundedPlayer) playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }
    private void handleCrouch() {
        //1 for standing, 0 for crouching
        targetCrouchFactor = inputManager.isCrouch() && groundedPlayer ? 0f : 1f;
        // Smoothly interpolate current crouch factor towards target crouch factor
        currentCrouchFactor = Mathf.SmoothDamp(currentCrouchFactor, targetCrouchFactor, ref crouchTransitionVelocity, smoothTime);
        // Calculate dynamic controller height and camera position based on current crouch factor
        float dynamicHeight = Mathf.Lerp(crouchHeight, startHeight, currentCrouchFactor);
        Vector3 dynamicCenter = Vector3.Lerp(new Vector3(startCenter.x, startCenter.y - (startHeight - crouchHeight) / 2, startCenter.z), startCenter,currentCrouchFactor);
        Vector3 dynamicCameraPosition = Vector3.Lerp(new Vector3(cameraTarget.transform.localPosition.x, cameraTargetOriginalYOffset - (startHeight - crouchHeight) / 2, cameraTarget.transform.localPosition.z), new Vector3(cameraTarget.transform.localPosition.x, cameraTargetOriginalYOffset, cameraTarget.transform.localPosition.z), currentCrouchFactor);
        controller.height = dynamicHeight;
        controller.center = dynamicCenter;
        cameraTarget.transform.localPosition = dynamicCameraPosition;
        if (inputManager.isCrouch()) {
            playerSpeed = crouchSpeed;
        }
    }
}
