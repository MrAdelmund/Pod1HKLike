using UnityEngine;
using UnityEngine.SceneManagement;

public class level1loader : MonoBehaviour
{
    public void RetryLastLevel()
    {
        // Gets the last saved scene name, or defaults to "city1" if nothing was saved
        string lastScene = PlayerPrefs.GetString("LastLevel", "city1");
        SceneManager.LoadScene(lastScene);
    }
}
