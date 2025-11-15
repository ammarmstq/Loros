using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.ComponentModel;

public class AttackButtonSpawner : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform buttonContainer;
    public TMP_Text Descriptiontxt;
    public Button confirmButton;
    public GameObject attackSelectPanel;

    private Dictionary<AttackData, Button> attackButtonMap = new Dictionary<AttackData, Button>();
    private List<AttackData> selectedAttacks = new List<AttackData>();

    private void Awake()
    {
        GameObject varGameObject = GameObject.Find("BattleSystem"); 

        varGameObject.GetComponent<NPCBattleSystem>().enabled = false;
    }

    void Start()
    {
        AttackData[] allAttacks = Resources.LoadAll<AttackData>("AttackSO");

        foreach (var atk in allAttacks)
        {
            Debug.Log("Loaded: " + atk.attackName);
        }

        foreach (AttackData attack in allAttacks)
        {
            GameObject newButton = Instantiate(buttonPrefab, buttonContainer);

            
            TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
                buttonText.text = attack.attackName;

            Button button = newButton.GetComponent<Button>();

            if (button != null)
            {
                attackButtonMap[attack] = button;

                // Capture the attack for the button click
                AttackData capturedAttack = attack;
                button.onClick.AddListener(() => onClickAttackButton(capturedAttack));
            }

        }

        confirmButton.onClick.AddListener(() => onClickConfirmButton(allAttacks));

        

    }

    void onClickAttackButton(AttackData attack)
    {
        Color selectedColor = new Color(0.7275f, 1f, 0.4867925f, 1f);

        if (selectedAttacks.Contains(attack))
        {
            selectedAttacks.Remove(attack);
            SetButtonColor(attack, Color.white); // Default color
        }
        else if (selectedAttacks.Count < 4)
        {
            selectedAttacks.Add(attack);
            SetButtonColor(attack, selectedColor); // Selected color
        }

        Descriptiontxt.text = "Type : " + attack.attackType + "\nDamage : " + attack.attackDmg + "\nDice Value : " + attack.diceValue;

        if (attack.heal == true)
        {
            Descriptiontxt.text += "\nHeal : " + attack.healAmt;
        }
    }

    void onClickConfirmButton(AttackData[] allAttacks)
    {
        if(selectedAttacks.Count >4 )
        {
            return;
        }
        else if(selectedAttacks.Count <=3 && selectedAttacks.Count <= allAttacks.Length)
        {
            return;
        }
        else
        {
            AttackSelectionData.selectedAttacks = new List<AttackData>(selectedAttacks);

            Debug.Log(AttackSelectionData.selectedAttacks.Count);
            Debug.Log("4th attack: " + AttackSelectionData.selectedAttacks[3]);

            attackSelectPanel.SetActive(false);

            GameObject varGameObject = GameObject.Find("BattleSystem");
            varGameObject.GetComponent<NPCBattleSystem>().enabled = true;
        }
    }

    void SetButtonColor(AttackData attack, Color color)
    {
        if (attackButtonMap.TryGetValue(attack, out Button button))
        {
            ColorBlock cb = button.colors;
            cb.normalColor = color;
            cb.selectedColor = color;
            cb.highlightedColor = color;
            button.colors = cb;
        }
    }
}
