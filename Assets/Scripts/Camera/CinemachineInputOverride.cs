using System;
using Cinemachine;
using UnityEngine;

public class CinemachineInputOverride : CinemachineExtension
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private float clamp = 80.0f;
    [SerializeField] private float yVel = 10.0f;
    [SerializeField] private float xVel = 10.0f;
    public Quaternion RawOrientation;
    private Vector3 startRot;
    protected override void Awake(){
        inputManager = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<InputManager>();
        base.Awake();
    }
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float time){
        if(vcam.Follow){
            // Debug.Log("yelo1");
            if(stage == CinemachineCore.Stage.Aim){
                // Debug.Log("yelo2");
                if(startRot == null){
                    // Debug.Log("yelo");
                    startRot = transform.localRotation.eulerAngles;
                }
                var (x, y) = (inputManager.getLook().x, inputManager.getLook().y);
                startRot.x = startRot.x + x*yVel*Time.deltaTime;
                startRot.y = startRot.y + y*xVel*Time.deltaTime;
                startRot.y = Math.Clamp(startRot.y, -clamp,clamp);
                state.RawOrientation = Quaternion.Euler(-startRot.y,startRot.x,0.0f);
                RawOrientation = Quaternion.Euler(0.0f, startRot.x, 0.0f);

            }
        }
    }

}
