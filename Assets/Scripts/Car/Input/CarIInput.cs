using UnityEngine;
using UnityEngine.InputSystem;

public class CarInput : MonoBehaviour
{
    [SerializeField] private BrakeLights brakeLights;
    public float Steer { get; private set; }     // -1 (left) to 1 (right)
    public float Throttle { get; private set; }  // 0 to 1
    public float Brake { get; private set; }     // 0 to 1

    private InputAction steerAction;
    private InputAction throttleAction;
    private InputAction brakeAction;
    private void Awake()
    {
        // STEER: A/D, arrow keys, left stick
        steerAction = new InputAction("Steer", InputActionType.Value);
        steerAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        steerAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
        steerAction.AddBinding("<Gamepad>/leftStick/x", processors: "axisDeadzone(min=0.15)");

        // THROTTLE: W, up arrow, right trigger
        throttleAction = new InputAction("Throttle", InputActionType.Value);
        throttleAction.AddBinding("<Keyboard>/w");
        throttleAction.AddBinding("<Keyboard>/upArrow");
        throttleAction.AddBinding("<Gamepad>/rightTrigger");

        // BRAKE: S, down arrow, space, left trigger, A/Cross button
        brakeAction = new InputAction("Brake", InputActionType.Value);
        brakeAction.AddBinding("<Keyboard>/s");
        brakeAction.AddBinding("<Keyboard>/downArrow");
        brakeAction.AddBinding("<Keyboard>/space");
        brakeAction.AddBinding("<Gamepad>/leftTrigger");
        brakeAction.AddBinding("<Gamepad>/buttonSouth");
    }

    private void OnEnable()
    {
        steerAction.Enable();
        throttleAction.Enable();
        brakeAction.Enable();
    }

    private void OnDisable()
    {
        steerAction.Disable();
        throttleAction.Disable();
        brakeAction.Disable();
    }
    public class CarMovement : MonoBehaviour
{
    [SerializeField] private CarInput carInput;

    void Update()
    {
        float steer = carInput.Steer;
        float throttle = carInput.Throttle;
        float brake = carInput.Brake;
        

        Debug.Log("Steer: " + steer + "  Throttle: " + throttle);
    }
}

    private void Update()
    {
        Steer = steerAction.ReadValue<float>();
        Throttle = throttleAction.ReadValue<float>();
        Brake = brakeAction.ReadValue<float>();
        

        if (brakeLights != null)
            brakeLights.setBraking(Brake > 0.1f);
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
}
