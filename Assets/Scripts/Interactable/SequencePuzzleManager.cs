using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SequencePuzzleManager : MonoBehaviour
{
   public GameObject[] screens;
    public Texture[] sequenceTextures;
    public Material activeScreenMaterial;
    public Material defaultScreenMaterial;
    [SerializeField] private GameObject monsters;
    public Dictionary<Texture, int> puzzleKey = new Dictionary<Texture, int>();
    private int[] sequenceOrder;
    private int currentInputIndex = 0;
    private bool sequenceCompleted = false;
    public bool puzzlePartTwoActive = false;
    public List<Container> Completion = new List<Container>();
    [SerializeField] private ObjectiveTracker objectiveTracker;
    public bool complete = false;
    [SerializeField] private LockerController lockerController;
    public event Action OnPuzzleCompleted;


    [SerializeField] private bool debugCheat = false;

void Update(){
    if((Completion.Count == 4 && !complete) || debugCheat && !complete){
        lockerController.OpenLocker();
        Debug.Log("Yaya");
        complete = true;
        OnPuzzleCompleted?.Invoke();

    }
    
}
void Awake() {
    OnPuzzleCompleted += DebugEventInvocation;
}

private void DebugEventInvocation() {
    Debug.Log("OnPuzzleCompleted was invoked.");
}

void OnDestroy() {
    OnPuzzleCompleted -= DebugEventInvocation; // Don't forget to unsubscribe
}
void GeneratePuzzleKey()
{
    puzzleKey.Clear();
    for (int i = 0; i < sequenceOrder.Length; i++){
        Texture symbolTexture = sequenceTextures[sequenceOrder[i]];
        puzzleKey[symbolTexture] = i + 1;
    }
    foreach (KeyValuePair<Texture, int> entry in puzzleKey){
        Debug.Log($"Symbol {entry.Key.name} corresponds to screen number {entry.Value}.");
    }
}

    public void StartPuzzle()
    {
        if (!sequenceCompleted){
            currentInputIndex = 0;
            GenerateSequence();
            GeneratePuzzleKey();
            StartCoroutine(DisplaySequence());
        }
    }


    void GenerateSequence()
    {
        // Ensure each texture is shown at least once
        List<int> textureIndices = new List<int>();
        for (int i = 0; i < sequenceTextures.Length; i++)
        {
            textureIndices.Add(i);
        }

        // Shuffle the list to randomize the order
        for (int i = 0; i < textureIndices.Count; i++)
        {
            int temp = textureIndices[i];
            int randomIndex = UnityEngine.Random.Range(i, textureIndices.Count);
            textureIndices[i] = textureIndices[randomIndex];
            textureIndices[randomIndex] = temp;
        }

        sequenceOrder = new int[screens.Length];
        for (int i = 0; i < sequenceOrder.Length; i++)
        {
            sequenceOrder[i] = textureIndices[i % textureIndices.Count];
        }
    }


    IEnumerator DisplaySequence()
    {
        yield return new WaitForSeconds(1f);
        foreach (int index in sequenceOrder)
        {
            GameObject screen = screens[index % screens.Length];
            MeshRenderer screenRenderer = screen.GetComponent<MeshRenderer>(); // Renderer for the screen's base material
            MeshRenderer quadRenderer = screen.transform.Find("ScreenOverlay").GetComponent<MeshRenderer>(); // Assuming the Quad is named "Quad" and is a direct child of the screen GameObject

            // Change the screen's base material to active (green)
            Material[] screenMaterials = screenRenderer.materials;
            screenMaterials[1] = activeScreenMaterial; 
            screenRenderer.materials = screenMaterials;

            Color opaqueColor = quadRenderer.material.color;
            opaqueColor.a = 1f;
            quadRenderer.material.color = opaqueColor; 
            quadRenderer.material.mainTexture = sequenceTextures[sequenceOrder[index]];

            yield return new WaitForSeconds(1f);

            // Reset the Quad texture to no texture
        // Reset the Quad texture and make it fully transparent
            quadRenderer.material.mainTexture = null; // Remove texture
            Color transparentColor = quadRenderer.material.color;
            transparentColor.a = 0f; // Fully transparent
            quadRenderer.material.color = transparentColor; 
            // Reset the screen's base material to its default state
            screenMaterials[1] = defaultScreenMaterial; // Reset only the first material
            screenRenderer.materials = screenMaterials;

            yield return new WaitForSeconds(0.5f); // Delay before showing the next image in sequence
        }
        sequenceCompleted = true; 
        
    }

    public void OnButtonPressed(int buttonIndex)
    {
    // Prevent any interaction if the sequence hasn't been fully displayed yet
    if (!sequenceCompleted) return;

    // Check if the pressed button matches the current sequence index
    if (sequenceOrder[currentInputIndex] == buttonIndex)
    {
        Debug.Log($"Correct button pressed: {buttonIndex + 1}");
        currentInputIndex++;
        if (currentInputIndex >= sequenceOrder.Length)
        {
            monsters.SetActive(true);
            Debug.Log("Sequence Completed Successfully!");
            sequenceCompleted = false;
            puzzlePartTwoActive = true;

        }
    }
    else
    {
        Debug.Log("Incorrect button, resetting puzzle.");
        // Reset the puzzle
        StartCoroutine(sequenceFail());
    }
    }
    public IEnumerator sequenceFail(){
        sequenceCompleted = false;
        puzzlePartTwoActive = false;
        yield return new WaitForSeconds(0.5f);
        StartPuzzle();
    }
    public void addCompletion(Container container){

        Completion.Add(container);

    }
    public bool Containing(Container container){
        return Completion.Contains(container);
    }
}
