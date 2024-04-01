using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class EyeGuyPuzzleController : MonoBehaviour
{
    [SerializeField] private GameObject[] eyeGuys;
    private int eyeGuysDestroyed = 0;
    private bool puzzleActive = false;
    public event Action OnPuzzleCompleted;
    [SerializeField] private LockerController lockerController;
    [SerializeField] private PlayerInventory playerInventory;

    private void PuzzleCompleted()
    {
        Debug.Log("All EyeGuys have been destroyed. Puzzle Completed!");
        lockerController.OpenLocker();
        OnPuzzleCompleted?.Invoke();
    }

    private void OnEnable()
    {
        playerInventory.OnGunPickedUp += () => ActivatePuzzle();

        foreach (var eyeGuyObject in eyeGuys)
        {
            eyeGuy eyeGuyScript = eyeGuyObject.GetComponent<eyeGuy>();
            if (eyeGuyScript != null)
            {
                eyeGuyScript.eyeGuyKilled += EyeGuyDestroyedHandler;
            }
        }
    }

    private void OnDisable()
    {
        playerInventory.OnGunPickedUp -= () => ActivatePuzzle();

        foreach (var eyeGuyObject in eyeGuys)
        {
            eyeGuy eyeGuyScript = eyeGuyObject.GetComponent<eyeGuy>();
            if (eyeGuyScript != null)
            {
                eyeGuyScript.eyeGuyKilled -= EyeGuyDestroyedHandler;
                Destroy(eyeGuyObject);
            }
        }
    }

    public void ActivatePuzzle()
    {
        puzzleActive = true;
        // Optionally, make EyeGuys active or visible here
        foreach (var eyeGuy in eyeGuys)
        {
            eyeGuy.gameObject.SetActive(true);
        }
    }

    private void EyeGuyDestroyedHandler()
    {
        if (!puzzleActive) return;

        eyeGuysDestroyed++;
        if (eyeGuysDestroyed >= eyeGuys.Length)
        {

            Debug.Log("KILL MYSELF");
            PuzzleCompleted();
        }
    }
}
