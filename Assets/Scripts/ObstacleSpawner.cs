using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    public List<GameObject> obstacleList;
    public float obstacleSpawnInterval;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obstacleSpawnInterval = Random.Range(4.0f, 5.0f);
        StartCoroutine("SpawnObstacleTimer");
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().isGameOver)
        {
            StopCoroutine("SpawnObstacleTimer");
        }
        
    }

    private void SpawnObstacle()
    {
        int randomNumber = Random.Range(0,obstacleList.Count);
        Instantiate(obstacleList[randomNumber], new Vector3(transform.position.x, transform.position.y+1, 0), Quaternion.identity);
    }

    IEnumerator SpawnObstacleTimer()
    {
        while(true)
        {
            SpawnObstacle();
            yield return new WaitForSeconds(obstacleSpawnInterval);
        }
    }



}

