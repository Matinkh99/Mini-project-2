using UnityEngine;

public class EndlessSectionHandler : MonoBehaviour
{
    Transform playerCarTranform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCarTranform = GameObject.FindGameObjectWithTag("player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float distanceToPlayer = transform.position.z-playerCarTranform.position.z;
        float lerpPercentage = 1.0f-(distanceToPlayer-100)/150.0f;
        lerpPercentage = Mathf.Clamp01(lerpPercentage);
          transform.position=Vector3.Lerp(new Vector3(transform.position.x,0,transform.position.z),new Vector3(transform.position.x,0,transform.position.z),lerpPercentage);
    }
}
