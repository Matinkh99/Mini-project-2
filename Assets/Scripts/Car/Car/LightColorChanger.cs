using UnityEngine;
using UnityEngine.InputSystem;

public class LightColorChanger : MonoBehaviour
{
    [SerializeField] private Color[] colors =
    {
        Color.white,
        new Color(1f, 0.6f, 0.2f),
        Color.red,
        Color.green,
        Color.blue,
        Color.magenta
    };

    private int currentIndex;

    private void Start()
    {
        Debug.Log("LightColorChanger is running on: " + gameObject.name);
    }

    private void Update()
    {
        bool pressed =
            (Keyboard.current != null && Keyboard.current.yKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame);

        if (!pressed) return;

        currentIndex = (currentIndex + 1) % colors.Length;
        Light[] allLights = FindObjectsByType<Light>(FindObjectsSortMode.None);

        int changed = 0;
        foreach (Light l in allLights)
        {
            // Keep the brake lights red
            if (l.name.StartsWith("BrakeLight")) continue;
            l.color = colors[currentIndex];
            changed++;
        }

        Debug.Log("Y pressed. Changed " + changed + " lights to color " + currentIndex);
    }
}