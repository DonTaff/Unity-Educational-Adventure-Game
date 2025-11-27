using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoBackQuiz2 : MonoBehaviour
{
     void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.UnloadSceneAsync(sceneName:"Quiz2");
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

}
