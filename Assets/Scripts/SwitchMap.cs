using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchMap : MonoBehaviour
{
    public GameObject CrossHair;
    public GameObject Event;

    void Update()
    {
        if (SceneManager.sceneCount == 1)
        {
            Cursor.lockState = CursorLockMode.Locked;
            CrossHair.SetActive(true);
            GetComponent<FirstPersonController>().enabled = true;
            Event.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.M) && SceneManager.sceneCount == 1)
        {
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene(sceneName:"Map",LoadSceneMode.Additive);
            CrossHair.SetActive(false);
            GetComponent<FirstPersonController>().enabled = false;
            Event.SetActive(false);
        }
    }
}
