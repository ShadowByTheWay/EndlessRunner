using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaclePrefabs; //this will get the prefab from unity
    [SerializeField] private Transform obstacleParent; //this will be the parent of all the obstacles
    [SerializeField] private float spawnInterval = 2f; //time in seconds between each spawn
    
    //int spawnInterval = 0; //time in seconds between each spawn

    private void Start()
    {
        //while(obstacleCount < 3)
        //{
        //    Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
        //    obstacleCount++;
        //}
        StartCoroutine(SpawnObstacle());
    }
    IEnumerator SpawnObstacle() //to create a pattern or routine
    {
        
        while (true)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)]; //this will randomly select an obstacle from the array
            Vector3 randomPosX = new Vector3(Random.Range(-4f, 4f), transform.position.y, transform.position.z);
            Instantiate(obstaclePrefab, randomPosX, Random.rotation, obstacleParent);
            yield return new WaitForSeconds(spawnInterval); //wait for 2 seconds before spawning the next obstacle
        }
    }
    //private void SpawnObject()
    //{
    //    Vector3 randomPosX = new Vector3(Random.Range(-4f, 4f), transform.position.y, transform.position.z);
    //    Instantiate(obstaclePrefab, randomPosX, Quaternion.identity);
    //}

    //private void MoveObject()
    //{
    //    transform.position += Vector3.back * Time.deltaTime * 5f; //this will move the obstacle forward
    //}
    //private void Update()
    //{
    //    spawnInterval += 1;
    //    if (spawnInterval == 120)
    //    {
    //        Invoke(nameof(SpawnObject), 0f);
    //        spawnInterval = 0;
    //    }
    //}
}
