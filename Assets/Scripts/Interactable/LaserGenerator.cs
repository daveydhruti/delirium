using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserGenerator : MonoBehaviour
{
    public GameObject laserBeamPrefab;

    void Start()
    {
        GameObject laserInstance = Instantiate(laserBeamPrefab, transform.position, transform.rotation);
        laserInstance.transform.SetParent(transform);
    }
}
