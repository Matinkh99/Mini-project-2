
using Unity.VisualScripting;
using UnityEngine;


public class BuildingMover : MonoBehaviour
{
    [Header("Road edges (world X of the car)")]
    [SerializeField] private float roadMinX = 0f;
    [SerializeField] private float roadMaxX = 8f;

    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float distance = 3f;       // how far it moves each way
    [SerializeField] private float returnSpeed = 3f;    // how fast it goes back
    [SerializeField] private bool randomStart = true;
    private Transform car;
    private Vector3 startLocalPos;
    private float timeOffset;
    private float currentOffset;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        startLocalPos = transform.localPosition;

        if (randomStart)
            timeOffset = Random.Range(0f, 10f);

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            car = player.transform;
        else
            Debug.LogWarning("BuildingMover: no object with tag Player found");
    }

    // Update is called once per frame
    private void Update()
    {
        if (car == null) return;

        bool offRoad = car.position.x < roadMinX || car.position.x > roadMaxX;

        float targetOffset = 0f;
        if (offRoad)
            targetOffset = Mathf.Sin(Time.time * speed + timeOffset) * distance;

        float step = (offRoad ? 100f : returnSpeed) * Time.deltaTime;
        currentOffset = Mathf.MoveTowards(currentOffset, targetOffset, step);

        Vector3 pos = startLocalPos;
        pos.x += currentOffset;
        transform.localPosition = pos;
    }
}
