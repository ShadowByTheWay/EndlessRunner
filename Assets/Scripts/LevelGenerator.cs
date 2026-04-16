using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] Transform platformParent; //this will be the parent of all the platforms
    [SerializeField] private GameObject platformPrefab; //this will get the prefab from unity
    private int startingPlatform = 8;
    [SerializeField] private float platformSpacing = 10f; //this will be the distance between each platform

    [SerializeField] private float moveSpeed = 8f;
    List<GameObject> platforms = new List<GameObject>();
    //[SerializeField] private float clampX = 2f;
    void Start()
    {
        //First we will instantiate the platform
        //Quaternion.identity means no rotation
        
        for (int i = 0; i < startingPlatform; i++)
        {
            SpawnPlatforms();
        }

    }
void Update()
    {
        MovePlatform();
    }
    private void SpawnPlatforms()
    {
 
            float spawnPositionZ = CalcSpawnPosZ();
            Vector3 platformSpawnPos = new Vector3 (transform.position.x, transform.position.y, spawnPositionZ); //this will create a new position for each platform
            //Vector3 newPosition = transform.position + new Vector3(0, 0, i * platformSpacing); //this will create a new position for each platform
            GameObject newPlatforms = Instantiate(platformPrefab, platformSpawnPos, Quaternion.identity, platformParent); //this will instantiate the platform at the new position
            platforms.Add(newPlatforms);

    }

    void MovePlatform()
    {

        for (int i = 0; i < platforms.Count; i++)
        {
            GameObject platform = platforms[i];
            platforms[i].transform.Translate(-transform.forward * Time.deltaTime * moveSpeed); //this will move the platform forward
        
            if (platform.transform.position.z <= Camera.main.transform.position.z - platformSpacing)
            {
                platforms.Remove(platform);
                Destroy(platform);
                SpawnPlatforms();
            }
        }
    }
    float CalcSpawnPosZ()
    {
        float spawnPositionZ; //to hold the value
        if (platforms.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }
        else
        {
            spawnPositionZ = platforms[platforms.Count - 1].transform.position.z + platformSpacing; //this will calculate the new position for the platform
        }
        return spawnPositionZ;
    }

    //private void ClampPlayer()
    //{
    //    if (transform.position.x > clampX)
    //    {
    //        transform.position = new Vector3(clampX, transform.position.y, transform.position.z);
    //    }
    //    else if (transform.position.x < -clampX)
    //    {
    //        transform.position = new Vector3(-clampX, transform.position.y, transform.position.z);
    //    }
    //}

}
