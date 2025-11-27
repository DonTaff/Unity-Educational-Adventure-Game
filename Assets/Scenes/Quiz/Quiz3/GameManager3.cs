using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class GameManager3 : MonoBehaviour{

    public BasicManager BC;

    public int CorrectAnswers;

    public Question[] questions;
    private static List<Question> unansweredQuestions;

    private Question currentQuestion;

    [SerializeField]
    private Text factsText;

    [SerializeField]
    private Text treuAnswerText;

    [SerializeField]
    private Text falseAnswerText;

    [SerializeField]
    private Animator animator;

    void Start()
    {
        CorrectAnswers = 0;
        BC = GameObject.Find("BasicManager").GetComponent<BasicManager> ();

        if (unansweredQuestions == null || unansweredQuestions.Count == 0)
        {
            unansweredQuestions = questions.ToList<Question>();
        }

        SetCurrentQuestion();

    }
    
    void SetCurrentQuestion()
    {
        int randomQuestionIndex = Random.Range (0, unansweredQuestions.Count);
        currentQuestion = unansweredQuestions[randomQuestionIndex];
        
        factsText.text = currentQuestion.fact;

        if (currentQuestion.isTrue)
        {
            treuAnswerText.text = "CORRECT";
            falseAnswerText.text = "WRONG";
        }
        else
        {
            treuAnswerText.text = "WRONG";
            falseAnswerText.text = "CORRECT";
        }

    }

    IEnumerator TransitionToNextQuestion()
    {
        unansweredQuestions.Remove(currentQuestion);

        yield return new WaitForSeconds(2);

        if (unansweredQuestions.Count == 0)
        {
            SceneManager.UnloadSceneAsync(sceneName:"Quiz3");
            Cursor.lockState = CursorLockMode.Locked;
            if (CorrectAnswers >= 2)
            {
                BC.isQuiz3Passed = 1;
            }
            else
            {
                BC.isQuiz3Passed = -1;
            }
        }
        else
        {
            SetCurrentQuestion();
            animator.ResetTrigger("True");
            animator.ResetTrigger("False");
            animator.SetTrigger("ResetTrue");
            animator.SetTrigger("ResetFalse");
        }

    }

    public void UserSelectTrue()
    {   
        animator.ResetTrigger("ResetTrue");
        animator.SetTrigger("True");
        if (currentQuestion.isTrue)
        {
            CorrectAnswers++;
        }

        StartCoroutine(TransitionToNextQuestion());

    }

    public void UserSelectFalse()
    {    
        animator.ResetTrigger("ResetFalse");
        animator.SetTrigger("False");
        if (!currentQuestion.isTrue)
        {
            CorrectAnswers++;
        }

        StartCoroutine(TransitionToNextQuestion());

    }

}
