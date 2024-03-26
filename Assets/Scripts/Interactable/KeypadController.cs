using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using JetBrains.Annotations;
public class KeypadController : MonoBehaviour
{
    public string correctPassword = "1234";
    private string enteredPassword = "";
    public TextMeshPro displayText;
    [SerializeField] private Material keypadMaterial;
    [SerializeField] private Color greenStatic = new Color(0.005384437f,0.2057442f,0.004528926f,0f);
    [SerializeField] private Color redStatic = new Color(2.08805f,0f,0f,0f); 
    [SerializeField] private Color greyStatic = new Color(1.031446f,1.031446f,1.031446f,0f);
    [SerializeField] private AudioClip wrongPasswordSound;

    [SerializeField] private AudioSource audioSource;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        UpdateDisplay();
        keypadMaterial.SetColor("Color",greyStatic);
    }

    public void ButtonPressed(string digit)
    {
        if (enteredPassword.Length < 4)
        {
            enteredPassword += digit;
            UpdateDisplay();
        }

        if (enteredPassword.Length == 4)
        {
            CheckPassword();
        }
    }

    void UpdateDisplay()
    {
        displayText.text = enteredPassword;
    }

    void CheckPassword()
    {
        if (enteredPassword == correctPassword)
        {
            keypadMaterial.SetColor("Color",greenStatic);
            Debug.Log("Unlocked");

        }
        else
        {
            StartCoroutine(IncorrectPassword());
        }
    }
    IEnumerator IncorrectPassword(){
        keypadMaterial.SetColor("Color", redStatic);
        audioSource.PlayOneShot(wrongPasswordSound);
        yield return new WaitForSeconds(wrongPasswordSound.length);
        keypadMaterial.SetColor("Color", greyStatic);
        enteredPassword = "";
        UpdateDisplay();
    }
}
