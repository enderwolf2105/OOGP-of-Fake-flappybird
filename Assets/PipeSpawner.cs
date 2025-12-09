using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float SpawnRate = 2;
    private float timer = 0;
    public float HeightOffset = 5;

    void SpawnPipe()
    {
        float lowestpoint = transform.position.y - HeightOffset;
        float highestpoint = transform.position.y + HeightOffset;

        Instantiate(pipe, new Vector3(transform.position.x ,Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
    }

    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < SpawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
           
        

    }
}
