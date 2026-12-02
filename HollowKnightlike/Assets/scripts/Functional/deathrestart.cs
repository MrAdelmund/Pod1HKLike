using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public void Retry()
    {
        // Reads the saved scene number and loads it
        SceneManager.LoadScene(PlayerPrefs.GetInt("LastLevel"));
    }
}