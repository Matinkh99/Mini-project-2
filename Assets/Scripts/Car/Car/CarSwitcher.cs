using UnityEngine;
using UnityEngine.InputSystem;

public class CarSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] carModels;
    [Header("siren")]
    [SerializeField]private int policeCarIndex=1;
    [SerializeField]private AudioClip sirenClip;
    [SerializeField,Range(0f,1f)]private float sirenVolume=0.6f;
    private int currentIndex;
    private InputAction switchAction;
    private AudioSource sirenSource;


    
    

    private void Awake()
    {
        switchAction = new InputAction("SwitchCar", InputActionType.Button);
        switchAction.AddBinding("<Keyboard>/c");
        switchAction.AddBinding("<Gamepad>/buttonEast");
        //creating the siren voice auto
        sirenSource=gameObject.AddComponent<AudioSource>();
        sirenSource.clip=sirenClip;
        sirenSource.loop=true;
        sirenSource.playOnAwake=false;
        sirenSource.spatialBlend=0f;
        sirenSource.volume=sirenVolume;
    
    }
    

    private void OnEnable()
    {

        switchAction.Enable();
    }

    private void OnDisable()
    {
        switchAction.Disable();
    }

    private void Start()
    {
        Debug.Log("CarSwitcher started. Cars in list: " + carModels.Length);

        if (carModels.Length == 0) return;

        currentIndex = 0;
        ShowCar(currentIndex);
    }

    private void Update()
    {
        if (switchAction.WasPressedThisFrame())
        {
            Debug.Log("Switch button pressed");

            if (carModels.Length == 0) return;

            currentIndex = (currentIndex + 1) % carModels.Length;
            ShowCar(currentIndex);
        }
    }

    private void ShowCar(int index)
    {
        for (int i = 0; i < carModels.Length; i++)
        {
            if (carModels[i] != null)
                carModels[i].SetActive(i == index);
        }
        Debug.Log("Showing car: " + carModels[index].name);
        UpdateSiren(index);
    }
    private void UpdateSiren(int index)
    {
        if(sirenClip==null)return;
        if (index == policeCarIndex)
        {
            if(!sirenSource.isPlaying)
            sirenSource.Play();
        }
        else
        {
            sirenSource.Stop();
        }
    }
}