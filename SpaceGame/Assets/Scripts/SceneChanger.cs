using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Used to change scene
    public void ChangeToScene(string targetSceneName)
    {
        SceneManager.LoadScene(targetSceneName);
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
}

    // Update is called once per frame
    void Update()
    {
        
    }
}


