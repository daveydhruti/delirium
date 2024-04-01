using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
    [SerializeField] private Canvas objectiveCanvas;
    [SerializeField] private GameObject[] puzzles;
    [SerializeField] private Animator canvasAnimator;
    [SerializeField] private TextMeshProUGUI objText;
    private int hullo = 1;

    private Queue<string> objectives = new Queue<string>();

    private void Start()
    {    
        objectives.Enqueue("Unlock the door");
        objectives.Enqueue("Destroy the asteroids");
        objectives.Enqueue("Charge the lazer Grid");
        objectives.Enqueue("Kill the imps");

        SequencePuzzleManager sequencePuzzleManager = puzzles[0].GetComponent<SequencePuzzleManager>();
        DeployAsteroids deployAsteroids = puzzles[1].GetComponent<DeployAsteroids>();
        AdapterMain adapterMain = puzzles[2].GetComponent<AdapterMain>();
        EyeGuyPuzzleController eyeGuyPuzzleController = puzzles[3].GetComponent<EyeGuyPuzzleController>();
        sequencePuzzleManager.OnPuzzleCompleted += () => OnPuzzleCompleted();
        deployAsteroids.OnPuzzleComplete += () => OnPuzzleCompleted();
        adapterMain.OnPuzzleCompleted += () => OnPuzzleCompleted();
        eyeGuyPuzzleController.OnPuzzleCompleted += () => OnPuzzleCompleted();
        if (objectives.Count > 0)
        Debug.Log("Startign memory puzzle");
            StartObjective(objectives.Peek());
    }

    private void OnPuzzleCompleted()
    {
        Debug.Log(hullo);
        hullo+=1;
        objectives.Dequeue();
        if (objectives.Count > 0){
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
        yield return new WaitForSeconds(1);
        canvas.enabled = false;
    }
}
