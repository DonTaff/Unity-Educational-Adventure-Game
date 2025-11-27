using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject BackGround;
    public GameObject BackGroundControls;

    void Start()
    {
        BackGroundControls.SetActive(false);
    }

    public void Resume()
    {
        SceneManager.UnloadSceneAsync(sceneName:"Menu");
    }

    public void Controls()
    {
        BackGroundControls.SetActive(true);
        BackGround.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            BackGroundControls.SetActive(false);
            BackGround.SetActive(true);
        }
    }
}
