using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoBackQuiz4 : MonoBehaviour
{
     void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.UnloadSceneAsync(sceneName:"Quiz4");
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

}
