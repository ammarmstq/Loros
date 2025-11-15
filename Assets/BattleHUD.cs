using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleHUD : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;

    public Slider hpSlider;
    public TextMeshProUGUI diceroll;
    public TextMeshProUGUI totalDiceroll;

    public void setHUD(Unit_BattleSystem unit)
    {
        nameText.text = unit.unitname;
        levelText.text = "LVL" + unit.unitlvl;
        hpSlider.maxValue = unit.maxHP;
        hpSlider.value = unit.currentHP;
        hpText.text = unit.currentHP + " HP";
    }

    public void setHP(int hp)
    {
        hpSlider.value = hp;
        hpText.text = hp + " HP";
    }

    public void setDiceRoll(int diceRoll)
    {
        diceroll.text= "Dice :" + diceRoll;
    }

    public void setTotalDiceRoll(int tDiceroll)
    {
        totalDiceroll.text = "Dice:" + tDiceroll;
    }


}
