using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leave : MonoBehaviour
{
   public BasicManager BC;
   public GameObject instructions;

   public void OnTriggerStay(Collider other)
    {
        if(other.tag == "Bus" && BC.Leave == true)
        {
            instructions.SetActive(true);
            if(Input.GetKeyDown(KeyCode.E))
                Application.Quit();
        }
    }

     public void OnTriggerExit(Collider other)
    {
        if(other.tag == "Bus" && BC.Leave == true)
        {
            instructions.SetActive(false);
        }
    }
}
