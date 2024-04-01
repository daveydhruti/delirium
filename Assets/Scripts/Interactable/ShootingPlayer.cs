using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShootingPlayer : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bullet;
    public float bulletSpeed = 50;
    Vector2 lookDirection;
    float lookAngle;
    public TextMeshPro ScoreCounter;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        lookDirection = GameObject.Find("2D Cam").GetComponent<Camera>().WorldToScreenPoint(Input.mousePosition);
        lookAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, Mathf.Clamp(lookAngle*3,10,170));

        if (Input.GetMouseButtonDown(0))
        {
            GameObject bulletClone = Instantiate(bullet);
            bulletClone.transform.position = firePoint.position;
            bulletClone.transform.rotation = Quaternion.Euler(0, 0, lookAngle);

            bulletClone.GetComponent<Rigidbody2D>().velocity = firePoint.right * bulletSpeed;
            Destroy(bulletClone, 2);
        }
    }
}
