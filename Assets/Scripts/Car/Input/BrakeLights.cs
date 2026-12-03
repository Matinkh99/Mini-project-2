using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class BrakeLights : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField] private BrakeLights brakeLights;
    [SerializeField] private Light[] Brakelights;
    [SerializeField] private float BrakeIntensity;
    [SerializeField] private float idleIntensity;
    [Header("optional glowing lens meshes")]
    [SerializeField] private Renderer [] lensRenderer;
    [SerializeField] private Color brakeColor = Color.red;
    [SerializeField] private Color idleColor = new Color(0.3f,0f,0f);

    private void Start()
    {
        setBraking(false);
    }
    private void Update()
    {
        var kb = Keyboard.current;
        if(kb==null)return;
        bool braking = kb.sKey.isPressed || kb.downArrowKey.isPressed || kb.spaceKey.isPressed;
        setBraking(braking);
    }
    public void setBraking(bool braking)
    {
        foreach(var l in Brakelights)
        {
            l.intensity=braking? BrakeIntensity:idleIntensity;
        }
        foreach(var r in lensRenderer)
        {
            r.material.EnableKeyword("_EMISSION");
            r.material.color= braking?brakeColor:idleColor;
            r.material.SetColor("_EmissionColor",braking?brakeColor*2f:Color.black);
        }
    }

}
