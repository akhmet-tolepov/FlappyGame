using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 4; 
    private float timer = 0;
    public float heightOffSet = 10;

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime; 
        }
        else
        {
            SpawnPipe();
            timer = 0; 
        }
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffSet;
        float highestPoint = transform.position.y + heightOffSet;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}