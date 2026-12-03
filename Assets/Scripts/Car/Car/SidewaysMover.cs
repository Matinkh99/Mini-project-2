using UnityEngine;

public class SidewaysMover : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float minX = 6f;
    [SerializeField]private float maxX = 6f;
    [SerializeField]private bool randomStart = true;
    private float timeOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if(randomStart)
        timeOffset = Random.Range(0f,20f);
    }

    // Update is called once per frame
    private void Update()
    {
        float Range = maxX - minX;
        maxX = 10f;
        minX = -10;
        if(Range<=0f)return;
        float x = minX + Mathf.PingPong(Time.time*speed+timeOffset,Range);
        Vector3 pos = transform.localPosition;
        pos.x=x;
        transform.localPosition=pos;
    }
    }