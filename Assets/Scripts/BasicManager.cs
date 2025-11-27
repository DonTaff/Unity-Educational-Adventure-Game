using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicManager : MonoBehaviour
{
    public int isQuiz1Passed = 0;
    public int isQuiz2Passed = 0;
    public int isQuiz3Passed = 0;
    public int isQuiz4Passed = 0;
    public int isQuiz5Passed = 0;
    public bool Leave;

    public GameObject Text;

    public void Update()
    {
        if ( isQuiz1Passed == 1 && isQuiz2Passed == 1 && isQuiz3Passed == 1 && isQuiz4Passed == 1 && isQuiz5Passed == 1 )
        {
            Text.SetActive(true);
            Leave = true;
        }
    }
    
}
