using UnityEngine;
using UnityEngine.InputSystem;

public class GamepadTest : MonoBehaviour
{
    void Update()
    {
        if (Gamepad.current == null)
        {
            Debug.Log("NO GAMEPAD DETECTED");
            return;
        }

        Debug.Log("Stick: " + Gamepad.current.leftStick.ReadValue() +
                  "  RT: " + Gamepad.current.rightTrigger.ReadValue());
    }
}