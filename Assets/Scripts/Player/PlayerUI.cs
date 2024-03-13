using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI interactText;
    public void updateInteractText(string promptMsg){
        interactText.text = promptMsg;
    }
}
