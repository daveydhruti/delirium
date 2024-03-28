using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeployAsteroids : MonoBehaviour
{

    public GameObject asteroidPrefab;
    public float respawnTime = 1.0f;
    private Vector2 screenBounds;
    public bool spawning = false;
    public bool GameStarted = false;
    public TextMeshProUGUI ScoreCounter;
    private int score;
    // Start is called before the first frame update
    void Start()
    {

        screenBounds = gameObject.GetComponent<Camera>().ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }

    private void spawnEnemy()
    {
        Debug.Log("Spawned Asteroid!");
        GameObject a = Instantiate(asteroidPrefab) as GameObject;
        a.transform.position = new Vector3(-105, Random.Range(-2, 5.5f), 21);
        Debug.Log(-screenBounds.y + "" +screenBounds.y);
        Destroy(a,6);
    }

    IEnumerator asteroidWave()
    {
        while (GameStarted && score < 10)
        {
            spawning = false;
            yield return new WaitForSeconds(respawnTime);
            spawnEnemy();
        }
    }
    // Update is called once per frame
    void Update()
    {
        ScoreCounter = GameObject.Find("ScoreCounter").GetComponent<TextMeshProUGUI>();

        score = int.Parse(ScoreCounter.text);

        if (spawning)
        {
            StartCoroutine(asteroidWave());
            Debug.Log("Spawn Loop");
        }
    }
}
