using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitScript : MonoBehaviour
{


    public static ExitScript service;
    public UIScript uiScript;
    // Start is called before the first frame update
    private void Awake()
    {
        service = this;
    }
    void Start()
    {

    }

    public void exit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void restart()
    {
        
       

        SceneManager.LoadScene(UIScript.sceneCurrent);


    }


    // Update is called once per frame
    void Update()
    {

    }
}
