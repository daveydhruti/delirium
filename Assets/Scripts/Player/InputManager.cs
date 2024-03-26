using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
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
            inputController.PlayerMovement.Sprint.performed += _ => sprinting = true;
            inputController.PlayerMovement.Sprint.canceled += _ => sprinting = false;
            inputController.PlayerMovement.Crouch.performed += _ => crouched = true;
            inputController.PlayerMovement.Crouch.canceled += _ => crouched = false;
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
    public bool isInteract(){
        return inputController.PlayerMovement.Interact.triggered;
    }
    public bool isUse(){
        return inputController.PlayerMovement.Use.triggered;
    }
    public bool dropItem(){
        return inputController.PlayerMovement.Drop.triggered;
    }
    public bool lazerHeld(){
        return inputController.PlayerMovement.Use.IsPressed();
    }
}
