using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit_BattleSystem : MonoBehaviour
{

    public string unitname;
    public int unitlvl;

    public int maxHP;
    public int currentHP;

    public int diceRoll;
    public int totalDiceRoll;

    public bool isTakingDamage(AttackData attackData)
    {
        if (attackData.heal == false)
        {
            currentHP -= attackData.attackDmg;
            if (currentHP < 0 )
            {
                currentHP = 0;
                return false;
            }
        }
        else
            currentHP += attackData.healAmt;

        if (currentHP <= 0)
        {
            return false;
        }
        else
            return true;
    }
}
