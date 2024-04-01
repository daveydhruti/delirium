using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Asteroid : MonoBehaviour
{

    public float speed = 5.0f;
    private Rigidbody2D rb;
    private Vector2 screenBounds;
    public Camera cam;
    public TextMeshProUGUI ScoreCounter;

    // Start is called before the first frame update
    void Start()
    {
        ScoreCounter = GameObject.Find("ScoreCounter").GetComponent<TextMeshProUGUI>();
        
        cam = GameObject.Find("2D Cam").GetComponent<Camera>();
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(-speed, 0);
        screenBounds = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        Debug.Log("Speed Updated!" +  transform.position.ToString() + screenBounds.x * 2);
    }

    // Update is called once per frame
    void Update()
    {
       
        if(transform.position.x < screenBounds.x * 2)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Increase score counter
        Debug.Log("Collision" + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Bullet"))
        {
            int score = int.Parse(ScoreCounter.text);
            if (score < 10)
            {
                ScoreCounter.text = (score + 1).ToString();
            }
        }
    }
}
