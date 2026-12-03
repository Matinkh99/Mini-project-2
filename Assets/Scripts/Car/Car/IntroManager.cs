using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class IntroManager : MonoBehaviour
{
    [SerializeField]private GameObject introPanel;
    [SerializeField]private TextMeshProUGUI countdownText;
    [SerializeField]private bool showOnlyOnce;
    private static bool introShown;
    private bool waiting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if(showOnlyOnce && introShown)
        {
            introPanel.SetActive(false);
            countdownText.gameObject.SetActive(false);
            return;
        }
        introShown = true;
        Time.timeScale=0f;
        introPanel.SetActive(true);
        countdownText.gameObject.SetActive(false);
        waiting=true;
    }
    

    // Update is called once per frame
    private void Update()
    {
        if(!waiting)return;
        bool pressed=(Keyboard.current!=null&&Keyboard.current.anyKey.wasPressedThisFrame)||(Gamepad.current!=null&&(Gamepad.current.buttonSouth.wasPressedThisFrame||Gamepad.current.startButton.wasPressedThisFrame));
        if (pressed)
        {
            waiting=false;
            StartCoroutine(countdown());
        }
    }
    private IEnumerator countdown()
    {
        introPanel.SetActive(false);
        countdownText.gameObject.SetActive(true);
        for(int i = 3; i > 0; i--)
        {
            countdownText.text=i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        countdownText.text="GO!";
        Time.timeScale=1f;
        yield return new WaitForSecondsRealtime(0.7f);
        countdownText.gameObject.SetActive(false);

    }
}
