using System.Threading;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject coinPrefabs;
    public GameObject MissilePrefabs;

    public float minSpawnlnterval = 0.5f;
    public float mxnSpawnlnterval = 2.0f;

    public float timer = 0.0f;
    public float nextSpawnTime;

    [Header("코인 출현 확률")]
    [Range(0f, 100f)]
    public float coinSpawnChance = 50;

    //Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetNextSpawnTime();
    }


    void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnlnterval, mxnSpawnlnterval);
    }

    //Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > nextSpawnTime)
        {
            SpawnObject();
            timer = 0.0f;
            SetNextSpawnTime();
        }

    }       

    void SpawnObject()
    {
        Transform spawnTransform = transform;
        int randomValue = Random.Range(0, 100);
        if (randomValue < coinSpawnChance)
        {
            Instantiate(coinPrefabs, spawnTransform.position, spawnTransform.rotation);
        }

        else
        {
            Instantiate(MissilePrefabs, spawnTransform.position, spawnTransform.rotation);
        }

        
    }


  
}

