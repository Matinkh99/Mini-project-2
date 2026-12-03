using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private CarHandler carHandler;
    [SerializeField] private CarInput carInput;

    void Update()
    {
        Vector2 input = Vector2.zero;
        input.x = carInput.Steer;                    // left stick, A/D, arrows
        input.y = carInput.Throttle - carInput.Brake; // trigger/W minus brake/S

        carHandler.setInput(input);

        // Restart: R on keyboard, Y/Triangle on controller
        bool restart = (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (restart)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
