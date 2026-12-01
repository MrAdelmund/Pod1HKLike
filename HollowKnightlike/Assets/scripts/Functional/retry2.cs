using UnityEngine;
using UnityEngine.SceneManagement;

public class leveltwoloader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void LoadLevel2()
    {
        SceneManager.LoadScene("fashionzone");
    }
}