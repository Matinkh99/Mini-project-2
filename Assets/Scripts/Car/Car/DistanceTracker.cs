using UnityEngine;
using TMPro;

public class DistanceTracker : MonoBehaviour
{
    
    [SerializeField] private Transform car;
    [SerializeField] private TextMeshProUGUI distanceText;
    private Vector3 LastPosition;
    private float distance;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        LastPosition = car.position;
    }

    // Update is called once per frame
    private void Update()
    {
      float moved = car.position.z-LastPosition.z;
      if(moved>0f)
         distance+=moved;
    LastPosition = car.position;
    distanceText.text=Mathf.FloorToInt(distance)+"m";       
    }
}
