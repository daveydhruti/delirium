using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public GameObject FPSCam;
    private CinemachineInputOverride CineController;
    // Start is called before the first frame update
    void Start()
    {
        CineController = FPSCam.gameObject.GetComponent<CinemachineInputOverride>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = CineController.RawOrientation;
    }
}
