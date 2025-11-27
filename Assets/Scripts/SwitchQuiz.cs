using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchQuiz : MonoBehaviour
{   
    public GameObject instructions;
    public GameObject CrossHair;
    public GameObject Event;
    public BasicManager BC;
    public GameObject PassText;
    public GameObject FailText;

    public void OnTriggerStay(Collider other)
    {
        BC = GameObject.Find("BasicManager").GetComponent<BasicManager> ();
        if(other.tag == "Quiz1" || other.tag == "Quiz2" || other.tag == "Quiz3" ||  other.tag == "Quiz4" || other.tag == "Quiz5" )
        {   
            instructions.SetActive(true);
            if (SceneManager.sceneCount == 1)
            {
                        Cursor.lockState = CursorLockMode.Locked;
                        CrossHair.SetActive(true);
                        Event.SetActive(true);
                        GetComponent<FirstPersonController>().enabled = true;
                        instructions.SetActive(true); 
            }

            if(Input.GetKeyDown(KeyCode.E) && SceneManager.sceneCount == 1)
            {
                SceneManager.LoadScene(sceneName:other.tag,LoadSceneMode.Additive);
                if (SceneManager.sceneCount == 2)
                {
                    instructions.SetActive(false);
                    Cursor.lockState = CursorLockMode.None;
                    CrossHair.SetActive(false);
                    Event.SetActive(false);
                    GetComponent<FirstPersonController>().enabled = false; 
                }           
            }

            if (BC.isQuiz1Passed == 1 && other.tag == "Quiz1")
            {
                FailText.SetActive(false);
                PassText.SetActive(true);
            }
            else if(BC.isQuiz1Passed == -1 && other.tag == "Quiz1")
            {
                PassText.SetActive(false);
                FailText.SetActive(true);
            }

            if (BC.isQuiz2Passed == 1 && other.tag == "Quiz2")
            {
                FailText.SetActive(false);
                PassText.SetActive(true);
            }
            else if(BC.isQuiz2Passed == -1 && other.tag == "Quiz2")
            {
                PassText.SetActive(false);
                FailText.SetActive(true);
            }

            if (BC.isQuiz3Passed == 1 && other.tag == "Quiz3")
            {
                FailText.SetActive(false);
                PassText.SetActive(true);
            }
            else if(BC.isQuiz3Passed == -1 && other.tag == "Quiz3")
            {
                PassText.SetActive(false);
                FailText.SetActive(true);
            }

            if (BC.isQuiz4Passed == 1 && other.tag == "Quiz4")
            {
                FailText.SetActive(false);
                PassText.SetActive(true);
            }
            else if(BC.isQuiz4Passed == -1 && other.tag == "Quiz4")
            {
                PassText.SetActive(false);
                FailText.SetActive(true);
            }

            if (BC.isQuiz5Passed == 1 && other.tag == "Quiz5")
            {
                FailText.SetActive(false);
                PassText.SetActive(true);
            }
            else if(BC.isQuiz5Passed == -1 && other.tag == "Quiz5")
            {
                PassText.SetActive(false);
                FailText.SetActive(true);
            }
        }
    } 

    public void OnTriggerExit(Collider other)
    {
        if(other.tag == "Quiz1" || other.tag == "Quiz2" || other.tag == "Quiz3" ||  other.tag == "Quiz4" || other.tag == "Quiz5" )  
            instructions.SetActive(false);
            PassText.SetActive(false);
            FailText.SetActive(false);
    }
}
