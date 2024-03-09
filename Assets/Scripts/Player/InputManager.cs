using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool crouched;
    private bool sprinting;
    private InputController inputController;
    private void Awake(){

        Cursor.visible  = false;
    }
    private void OnEnable()
    {
        if(inputController == null){
            inputController = new InputController();
            inputController.PlayerMovement.Move.performed += i => moveInput = i.ReadValue<Vector2>();
            inputController.PlayerMovement.Move.canceled += i => moveInput = Vector2.zero;
            inputController.PlayerMovement.Look.performed += i => lookInput = i.ReadValue<Vector2>();
            inputController.PlayerMovement.Sprint.performed += i => sprinting = true;
            inputController.PlayerMovement.Sprint.canceled += i => sprinting = false;
            inputController.PlayerMovement.Crouch.performed += i => crouched = true;
            inputController.PlayerMovement.Crouch.canceled += i => crouched = false;

        }
        inputController.Enable();
        
    }
    private void OnDisable()
    {
        inputController.PlayerMovement.Move.performed -= i => moveInput = i.ReadValue<Vector2>();
        inputController.PlayerMovement.Look.performed -= i => lookInput = i.ReadValue<Vector2>();
        inputController.Disable();
    }
    public bool isJump(){
        return inputController.PlayerMovement.Jump.triggered;
    }
    public Vector2 getMove(){
        return moveInput;
    }
    public Vector2 getLook(){
        return lookInput;
    }
    public bool isSprint(){
        return sprinting;
    }
    public bool isCrouch(){
        return crouched;
    }
}
