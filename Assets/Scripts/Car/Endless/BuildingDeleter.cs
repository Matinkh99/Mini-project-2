using UnityEngine;

public class BuildingDeleter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(Time.time);
        if(Time.time > 5)
        {
            var rand = Random.Range(0, 100);
            if(rand > 50) Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
