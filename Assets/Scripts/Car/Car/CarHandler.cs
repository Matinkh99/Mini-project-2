using System;
using UnityEngine;

public class CarHandler : MonoBehaviour
{
    [SerializeField]
    Rigidbody rb;
    [SerializeField]
    Transform gameModel;
    float maxSteerVelocity = 2;
    float maxForwardVelocity = 30f;
    float accelerationMultiplier = 3f;
    float breaksmultiplier = 15;
    float steeringMultiplier = 5;
    Vector2 input = Vector2.zero;
    void Start()
    {
        
    }
    void Update()
    {
        gameModel.transform.rotation = Quaternion.Euler(0,rb.linearVelocity.x*5,0);

    }
    void FixedUpdate()
    {
        if(input.y>0)
           Accelerate();
        else
             rb.linearDamping = 0.2f;
        if(input.y<0)
             Brake();
        Steer();
        if(rb.linearVelocity.z<=0)
            rb.linearVelocity = Vector3.zero;

        
    

    }
    void Accelerate()
    {
        rb.linearDamping=0;
        if(rb.linearVelocity.z>=maxForwardVelocity)
             return;
    
        rb.AddForce(rb.transform.forward *accelerationMultiplier*input.y);
    }
    void Brake()
    {
        if(rb.linearVelocity.z<=0)
        return;

        rb.AddForce(transform.forward*breaksmultiplier*input.y);

    }
    void Steer()
    {
        //moves the car sideways
        float speedBaseSteerLimit = rb.linearVelocity.z/5.0f;
        speedBaseSteerLimit = Mathf.Clamp01(speedBaseSteerLimit);
        if(Mathf.Abs(input.x)>0)
        {
            rb.AddForce(rb.transform.right*steeringMultiplier*input.x*speedBaseSteerLimit);
            float normalizedx = rb.linearVelocity.x/maxSteerVelocity;
            
            normalizedx = Mathf.Clamp(normalizedx,-1.0f,1.0f);
            rb.linearVelocity = new Vector3(normalizedx*maxSteerVelocity,0,rb.linearVelocity.z);
        }
        else
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, new Vector3(0,0,rb.linearVelocity.z),Time.fixedDeltaTime*3);
        }
    }

    public void setInput(Vector2 inputVector)
    {
        inputVector.Normalize();
        input = inputVector;
    }

}

