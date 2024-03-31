using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
    [SerializeField] private Canvas objectiveCanvas;
    [SerializeField] private GameObject[] puzzles; // Array of puzzle GameObjects
    [SerializeField] private Animator canvasAnimator;
    [SerializeField] private TextMeshProUGUI objText;

    private Queue<string> objectives = new Queue<string>();

    private void Start()
    {    
        objectives.Enqueue("Memory");
        objectives.Enqueue("Confront Eye Guy");
        // objectives.Enqueue("Confront Eye Guy");

        // Subscribe to puzzle completion events

        SequencePuzzleManager sequencePuzzleManager = puzzles[0].GetComponent<SequencePuzzleManager>();
        EyeGuyPuzzleController eyeGuyPuzzleController = puzzles[1].GetComponent<EyeGuyPuzzleController>();
        sequencePuzzleManager.OnPuzzleCompleted += () => OnPuzzleCompleted();
        eyeGuyPuzzleController.OnPuzzleCompleted += () => OnPuzzleCompleted();
        if (objectives.Count > 0)
        Debug.Log("Startign memory puzzle");
            StartObjective(objectives.Peek());
    }

    private void OnPuzzleCompleted()
    {
        Debug.Log("Finished Memory");
        objectives.Dequeue();
        if (objectives.Count > 0){
            Debug.Log("Playing eyehuy");
            PlayNext(objectives.Peek());
        }
        else{
            PlayFinal();
        }
    }

    public void StartObjective(string objectiveText)
    {
        objText.SetText(objectiveText);
        objectiveCanvas.gameObject.SetActive(true);
        canvasAnimator.SetTrigger("FadeIn");
    }

    public void PlayNext(string objectiveText)
    {
        StartCoroutine(PlayNextTransition(objectiveText));
    }

    IEnumerator PlayNextTransition(string objectiveText)
    {
        canvasAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f); 
        objText.SetText(objectiveText);
        canvasAnimator.SetTrigger("FadeIn");
    }

    public void PlayFinal()
    {
        canvasAnimator.SetTrigger("FadeOut");
        StartCoroutine(DisableAfterAnimation(objectiveCanvas));
    }

    private IEnumerator DisableAfterAnimation(Canvas canvas)
    {
        yield return new WaitForSeconds(1); // Wait for fade out animation to complete
        canvas.enabled = false;
    }
}
