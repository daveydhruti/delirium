using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMap : MonoBehaviour
{
    public Transform player;

    public GameObject cam;

    void Start()
    {
        cam = GameObject.Find("FirstPersonCam");    
    }

    void LateUpdate()
    {
        Quaternion rawOrientation = cam.GetComponent<CinemachineInputOverride>().RawOrientation;
        Vector3 newPosition = player.position;
        newPosition.y = transform.position.y;
        transform.position = newPosition;

        transform.rotation = Quaternion.Euler(90f, rawOrientation.eulerAngles.y, 0f);
    }
}