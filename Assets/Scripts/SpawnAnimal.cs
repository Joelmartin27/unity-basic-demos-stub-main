using UnityEngine;

public class SpawnAnimal : MonoBehaviour
{
    float timestamp;
    public float spawnrate = 1.0f;
    public GameObject myPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float elapsedTime = Time.time;
        if(elapsedTime > timestamp + spawnrate){
            GameObject animal = Instantiate(myPrefab, new Vector3(Random.Range(-2f, 2f),
            0f, Random.Range(-2f, 2f)), Quaternion.AngleAxis(Random.Range(0, 360),
            transform.up));
            timestamp = elapsedTime;
        }
        
    }
}
