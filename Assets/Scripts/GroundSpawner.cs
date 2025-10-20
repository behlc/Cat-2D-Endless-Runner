using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour
{
    //[SerializeField] GameObject platform1, platform2, platform3;
    bool hasPlatform = true;

    public List<GameObject> platformList;
    [SerializeField] private float offsetX;
    [SerializeField] private float offsetY;
    public float lastSpawnedY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasPlatform)
        {
            SpawnPlatform();
            hasPlatform = true;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Ground"))
        {
            hasPlatform = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            hasPlatform = false;
        }
    }

    public void SpawnPlatform()
    {
        int randomNumber = Random.Range(0,platformList.Count);
        int randomOffset = Random.Range(-1,1);

        Instantiate(platformList[randomNumber], new Vector3(transform.position.x + offsetX, randomOffset * offsetY, 0), Quaternion.identity);
        lastSpawnedY = transform.position.y;


        //if (randomNumber == 1)
        //{
            //Instantiate(platform1, new Vector3(transform.position.x + 3, -3.78f, 0), Quaternion.identity);
        //}

        //if (randomNumber == 2)
        //{
        //    Instantiate(platform2, new Vector3(transform.position.x + 3, -2.05f, 0), Quaternion.identity);
        //}

        //if (randomNumber == 3)
        //{
        //    Instantiate(platform3, new Vector3(transform.position.x + 3, -1.04f, 0), Quaternion.identity);
        //}
    }
}
