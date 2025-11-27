using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchNotes : MonoBehaviour
{   
    public GameObject instructions;
    public GameObject CrossHair;
    public GameObject Event;

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == "Notes1" || other.tag == "Notes2" || other.tag == "Notes3" ||  other.tag == "Notes4" || other.tag == "Notes5" )
        {   
            instructions.SetActive(true);
            if (SceneManager.sceneCount == 1)
            {
                        Cursor.lockState = CursorLockMode.Locked;
                        CrossHair.SetActive(true);
                        Event.SetActive(true);
                        GetComponent<FirstPersonController>().enabled = true; 
            } 

            if(Input.GetKeyDown(KeyCode.E) && SceneManager.sceneCount == 1)
            {
                SceneManager.LoadScene(sceneName:other.tag,LoadSceneMode.Additive);
                if (SceneManager.sceneCount == 2)
                {
                    Cursor.lockState = CursorLockMode.None;
                    CrossHair.SetActive(false);
                    Event.SetActive(false);
                    GetComponent<FirstPersonController>().enabled = false; 
                }           
            }
        }
    } 

    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Notes1" || other.tag == "Notes2" || other.tag == "Notes3" ||  other.tag == "Notes4" || other.tag == "Notes5" )  
            instructions.SetActive(false);
    }
}
