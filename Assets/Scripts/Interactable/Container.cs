using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Container : MonoBehaviour
{
    public Texture containerSymbol;
    [SerializeField] private CoreHeap coreHeap;
    [SerializeField] private SequencePuzzleManager sequencePuzzleManager;
    private int objectCount = 0;
    public bool isComplete = false;
    private void Update()
    {
        if(sequencePuzzleManager.puzzlePartTwoActive){
            IsCorrectCount(sequencePuzzleManager.puzzleKey);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(sequencePuzzleManager.puzzlePartTwoActive){
        if (other.CompareTag("Core")){
            objectCount++;
            coreHeap.destroyCore();
            Debug.Log($"Object thrown into {containerSymbol.name} container. Total count: {objectCount}");
        }
        }

    }

    public int GetObjectCount()
    {
        return objectCount;
    }

    public void ResetContainer()
    {
        objectCount = 0;
    }

    public void IsCorrectCount(Dictionary<Texture, int> puzzleKey)
    {
        if (puzzleKey.ContainsKey(containerSymbol) && puzzleKey[containerSymbol] > objectCount)
        {
        }
        else if(puzzleKey[containerSymbol] == objectCount){
            isComplete = true;
            if(!sequencePuzzleManager.Containing(this)){
                sequencePuzzleManager.addCompletion(this);
            }
        }
        else{
            ResetContainer();
            StartCoroutine(sequencePuzzleManager.sequenceFail());
        }

    }
}
