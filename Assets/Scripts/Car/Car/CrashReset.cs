using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashReset : MonoBehaviour
{
    [SerializeField] private float restartDelay = 0.5f;

    private bool crashed;

    private void OnCollisionEnter(Collision collision)
    {
        if (crashed) return;

        // Ignore the road/ground: its surface points upward
        if (collision.GetContact(0).normal.y > 0.5f) return;

        Debug.Log("CRASHED into: " + collision.collider.name);

        crashed = true;
        Invoke(nameof(RestartScene), restartDelay);
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}