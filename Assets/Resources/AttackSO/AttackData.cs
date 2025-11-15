using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    public string attackID;
    public string attackName;
    public string attackType;
    public int attackDmg;
    public int diceValue;
    public bool heal;
    public int healAmt;
}
