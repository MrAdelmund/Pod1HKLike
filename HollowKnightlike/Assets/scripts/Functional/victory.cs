using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossVictoryWatcher : MonoBehaviour
{
    [SerializeField] private GameObject bossObject;
    [SerializeField] private float delayBeforeLoad = 1.5f;
    [SerializeField] private string victorySceneName = "victory";

    private bool isLoading;

    private void Update()
    {
        // Triggers once when the boss GameObject is destroyed
        if (bossObject == null && !isLoading)
        {
            isLoading = true;
            StartCoroutine(LoadVictoryAfterDelay());
        }
    }

    private IEnumerator LoadVictoryAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayBeforeLoad);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(victorySceneName);
        while (asyncLoad != null && !asyncLoad.isDone)
        {
            yield return null;
        }
    }
}