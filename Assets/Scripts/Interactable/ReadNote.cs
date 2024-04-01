using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ReadNote : InteractionMaster
{
    [SerializeField] TextMeshProUGUI tmPro;
    [SerializeField] Image img;
    [SerializeField] Slider slider;
    [SerializeField] GameObject Page;
    [SerializeField] PlayerController playerController;
    [SerializeField] string content;
    [SerializeField] TextMeshProUGUI contentField;
    private void Awake()
    {
        Page.SetActive(false);
    }
    protected override void Interact(){
        tmPro.enabled = false;
        img.enabled = false;
        playerController.enabled = false;
        Page.SetActive(true);
        contentField.text = content;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void exitLog(){
        Page.SetActive(false);
        tmPro.enabled = true;
        img.enabled = true;
        slider.enabled = true;
        playerController.enabled = true;
    }
}
