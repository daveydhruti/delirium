using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System;
public class KeypadController : MonoBehaviour
{
    public string correctPassword = "7158";
    private string enteredPassword = "";
    public TextMeshPro displayText;
    [SerializeField] private Material keypadMaterial;
    [SerializeField] private Color greenStatic = new Color(0.03276082f,0.2767295f,0.006091484f,0f);
    [SerializeField] private Color redStatic = new Color(2.08805f,0f,0f,0f); 
    [SerializeField] private Color greyStatic = new Color(1.031446f,1.031446f,1.031446f,0f);
    [SerializeField] private AudioClip wrongPasswordSound;
    [SerializeField] private AudioClip unlock;
    public event Action IsUnlocked;

    private AudioSource audioSource;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        UpdateDisplay();
        keypadMaterial.SetColor("_Color",greyStatic);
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
            keypadMaterial.SetColor("_Color",greenStatic);
            audioSource.PlayOneShot(unlock);
            doSomething();

        }
        else
        {
            StartCoroutine(IncorrectPassword());
        }
    }
    IEnumerator IncorrectPassword(){
        keypadMaterial.SetColor("_Color", redStatic);
        audioSource.PlayOneShot(wrongPasswordSound);
        yield return new WaitForSeconds(wrongPasswordSound.length);
        keypadMaterial.SetColor("_Color", greyStatic);
        enteredPassword = "";
        UpdateDisplay();
    }
    private void doSomething(){
        IsUnlocked?.Invoke();
    }
}
