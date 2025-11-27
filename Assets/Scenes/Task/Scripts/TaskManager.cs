using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskManager : MonoBehaviour
{
    [SerializeField]
    private Text Chapter1;

    [SerializeField]
    private Text Chapter2;

    [SerializeField]
    private Text Chapter3;

    [SerializeField]
    private Text Chapter4;

    [SerializeField]
    private Text Chapter5;

    public BasicManager BC;

    void Start()
    {
        BC = GameObject.Find("BasicManager").GetComponent<BasicManager> ();
    }

    public void Update()
    {
        if(BC.isQuiz1Passed == 1)
        {
            Chapter1.color = Color.green;
        }
        else
        {
            Chapter1.color = Color.red;
        }

        if(BC.isQuiz2Passed == 1)
        {
            Chapter2.color = Color.green;
        }
        else
        {
            Chapter2.color = Color.red;
        }

        if(BC.isQuiz3Passed == 1)
        {
            Chapter3.color = Color.green;
        }
        else
        {
            Chapter3.color = Color.red;
        }

        if(BC.isQuiz4Passed == 1)
        {
            Chapter4.color = Color.green;
        }
        else
        {
            Chapter4.color = Color.red;
        }

        if(BC.isQuiz5Passed == 1)
        {
            Chapter5.color = Color.green;
        }
        else
        {
            Chapter5.color = Color.red;
        }
    }
}
