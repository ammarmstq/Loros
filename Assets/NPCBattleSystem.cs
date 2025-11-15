using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public enum BattleState { START, ROLLDICE, ATTACKSELECT, ATTACK, WON, LOST  }
public class NPCBattleSystem : MonoBehaviour
{
    public BattleState state;

    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    Unit_BattleSystem playerUnit;
    Unit_BattleSystem enemyUnit;

    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public int playerRollDice;
    public int enemyRollDice;

    public int playerTotalDice;
    public int enemyTotalDice;

    public TextMeshProUGUI playerDicerolltxt;
    public TextMeshProUGUI playerTotalDicerolltxt;

    public TextMeshProUGUI enemyDicerolltxt;
    public TextMeshProUGUI enemyTotalDicerolltxt;

    private AttackData playerAttackData1;
    private AttackData playerAttackData2;
    private AttackData playerAttackData3;
    private AttackData playerAttackData4;

    public Button attbutton1;
    public Button attbutton2;
    public Button attbutton3;
    public Button attbutton4;

    public AttackData EnemyAttackData1;
    public AttackData EnemyAttackData2;
    public AttackData EnemyAttackData3;
    public AttackData EnemyAttackData4;

    private EnemySO enemySO;

    [SerializeField]
    private bool skipRound; 
    void Start()
    {
        state = BattleState.START;
        setupBattle();
        assignAttack();
        loadEnemyAttacks();
    }

    void setupBattle()
    {

        Debug.Log("Setup battle 4th attack:" + AttackSelectionData.selectedAttacks[0]);
        GameObject playerGO = Instantiate(playerPrefab, playerBattleStation);
        playerUnit = playerGO.GetComponent<Unit_BattleSystem>();

        GameObject enemyGO = Instantiate(enemyPrefab, enemyBattleStation); 
        enemyUnit = enemyGO.GetComponent<Unit_BattleSystem>();

        playerHUD.setHUD(playerUnit);
        enemyHUD.setHUD(enemyUnit);
        
        playerTotalDice = 0;
        enemyTotalDice = 0;

        state = BattleState.ROLLDICE;
    }

    void assignAttack()
    {
        Debug.Log(AttackSelectionData.selectedAttacks[3]);

        playerAttackData1 = AttackSelectionData.selectedAttacks[0];
        attbutton1.GetComponentInChildren<TMP_Text>().text = AttackSelectionData.selectedAttacks[0].attackName +
            " (" + AttackSelectionData.selectedAttacks[0].diceValue +")";
        attbutton1.onClick.AddListener(() => onAttackButton(AttackSelectionData.selectedAttacks[0]));

        playerAttackData2 = AttackSelectionData.selectedAttacks[1];
        attbutton2.GetComponentInChildren<TMP_Text>().text = AttackSelectionData.selectedAttacks[1].attackName +
            " (" + AttackSelectionData.selectedAttacks[1].diceValue + ")";
        attbutton2.onClick.AddListener(() => onAttackButton(AttackSelectionData.selectedAttacks[1]));

        playerAttackData3 = AttackSelectionData.selectedAttacks[2];
        attbutton3.GetComponentInChildren<TMP_Text>().text = AttackSelectionData.selectedAttacks[2].attackName + 
            " (" + AttackSelectionData.selectedAttacks[2].diceValue + ")";
        attbutton3.onClick.AddListener(() => onAttackButton(AttackSelectionData.selectedAttacks[2]));

        playerAttackData4 = AttackSelectionData.selectedAttacks[3];
        attbutton4.GetComponentInChildren<TMP_Text>().text = AttackSelectionData.selectedAttacks[3].attackName +
            " (" + AttackSelectionData.selectedAttacks[3].diceValue + ")";
        attbutton4.onClick.AddListener(() => onAttackButton(AttackSelectionData.selectedAttacks[3]));
    }

    void loadEnemyAttacks()
    {
        EnemySO[] allEnemies = Resources.LoadAll<EnemySO>("EnemySO");

        foreach (var enemy in allEnemies)
        {
            if (enemy.enemyID == "0001")
                enemySO = enemy;
        }

        AttackData[] allAttacks = Resources.LoadAll<AttackData>("AttackSO");

        foreach (var atk in allAttacks)
        {
            if (enemySO.attackID1 == atk.attackID)
            {
                EnemyAttackData1 = atk;
            }
            else if (enemySO.attackID2 == atk.attackID)
            {
                EnemyAttackData2 = atk;
            }
            else if (enemySO.attackID3 == atk.attackID)
            {
                EnemyAttackData3 = atk;
            }
            else if (enemySO.attackID4 == atk.attackID)
            {
                EnemyAttackData4 = atk;
            }
            else
            {
                
            }
        }

        Debug.Log("Enemy Attack 1"+EnemyAttackData1+"\n2"+EnemyAttackData2+ "\n3" + EnemyAttackData2 + "\n4" + EnemyAttackData4);
    }
    public void onDiceRollButton()
    {
        if (state != BattleState.ROLLDICE)
        {
            return;
        }

        //StartCoroutine (rolldice());

        rolldice();
    }
    public void rolldice()
    {
        playerRollDice = Random.Range(0, 6);
        playerTotalDice = playerTotalDice + playerRollDice;

        playerDicerolltxt.text = "Roll Dice : " + playerRollDice;
        playerTotalDicerolltxt.text = "Total : " + playerTotalDice;
        

        //yield return new WaitForSeconds(3f);

        enemyRollDice = Random.Range(0, 6);
        enemyTotalDice = enemyTotalDice + enemyRollDice;

        enemyDicerolltxt.text = "Dice : " + enemyRollDice;
        enemyTotalDicerolltxt.text = "Total : " + enemyTotalDice;

        skipRound = false;

        state = BattleState.ATTACKSELECT;
    }

    public void onAttackButton(AttackData attack)
    {
        if (state != BattleState.ATTACKSELECT)
        {
            return;
        }
        
        if (attack.diceValue > playerTotalDice)
        {
            Debug.Log("Insufficient dice value");
            return;
        }

        else
        {
            bool isPlayerDead = false;
            bool isEnemyDead = false;
            if (skipRound == false)
            {
                Debug.Log("Player selected: " + attack.name);

                if (attack.heal != true)
                {
                    isEnemyDead = !enemyUnit.isTakingDamage(attack);
                    playerTotalDice -= attack.diceValue;
                    enemyHUD.setHP(enemyUnit.currentHP);
                }
                else
                {
                    isPlayerDead = !playerUnit.isTakingDamage(attack);
                    playerTotalDice -= attack.diceValue;
                    playerHUD.setHP(playerUnit.currentHP);
                }
                playerTotalDicerolltxt.text = "Total : " + playerTotalDice;
            }

            if (enemyAttackDecision() != null)
            {
                AttackData enemyAttack = enemyAttackDecision();

                if (enemyAttack.heal != true)
                {
                    isPlayerDead = !playerUnit.isTakingDamage(enemyAttack);
                    enemyTotalDice -= enemyAttack.diceValue;
                    playerHUD.setHP(playerUnit.currentHP);
                }
                else
                {
                    isEnemyDead = !enemyUnit.isTakingDamage(enemyAttack);
                    enemyTotalDice -= enemyAttack.diceValue;
                    enemyHUD.setHP(enemyUnit.currentHP);
                }
                enemyTotalDicerolltxt.text = "Total : " + enemyTotalDice;
            }

            if (!isPlayerDead && !isEnemyDead)
            {
                state = BattleState.ROLLDICE;
            }
            else if(isPlayerDead && !isEnemyDead )
            {
                state = BattleState.LOST;
            }
            else if (!isPlayerDead && isEnemyDead )
            {
                state = BattleState.WON;
            }
        }

    }



    AttackData enemyAttackDecision()
    {
        if (enemyUnit.currentHP > enemyUnit.maxHP * 0.5)
        {
                return pickHighestAttackDMG();
        }
        else if (checkWillIDie() == true)
        {
            if (playerTotalDice > 3)
            {
                return pickHighestAttackDMG();
            }
            else
                return pickHealAttack();
        }
        else
        {
            if (playerTotalDice > 3)
            {
                return pickHealAttack();
            }
            else
                return pickHighestAttackDMG();
        }

    }

    AttackData pickHealAttack()
    {
        if (HealAttackCount() == 1)
        {
            if (EnemyAttackData1.heal == true && enemyTotalDice >= EnemyAttackData1.diceValue)
            {
                return EnemyAttackData1;
            }
            else if (EnemyAttackData2.heal == true && enemyTotalDice >= EnemyAttackData2.diceValue)
            {
                return EnemyAttackData2;
            }
            else if (EnemyAttackData3.heal == true && enemyTotalDice >= EnemyAttackData3.diceValue)
            {
                return EnemyAttackData3;
            }
            else if (EnemyAttackData4.heal == true && enemyTotalDice >= EnemyAttackData4.diceValue)
            {
                return EnemyAttackData4;
            }
            else
                return pickHighestAttackDMG();
        }

        else if (HealAttackCount() >1)
        {
            if (EnemyAttackData1.healAmt >= EnemyAttackData2.healAmt && EnemyAttackData1.healAmt >= EnemyAttackData3.healAmt &&
            EnemyAttackData1.healAmt >= EnemyAttackData4.healAmt && enemyTotalDice >= EnemyAttackData1.diceValue)
            {
                return EnemyAttackData1;
            }
            else if (EnemyAttackData2.healAmt >= EnemyAttackData3.healAmt && EnemyAttackData2.healAmt >= EnemyAttackData4.healAmt && 
                enemyTotalDice >= EnemyAttackData2.diceValue)
            {
                return EnemyAttackData2;
            }
            else if (EnemyAttackData3.healAmt >= EnemyAttackData4.healAmt && enemyTotalDice >= EnemyAttackData3.diceValue)
            {
                return EnemyAttackData3;
            }
            else if (EnemyAttackData4.healAmt > 0 && enemyTotalDice >= EnemyAttackData4.diceValue)
            { 
                return EnemyAttackData4; 
            }
            else
                return pickHighestAttackDMG();
        }

        else 
            return pickHighestAttackDMG();
    }

    int HealAttackCount()
    {
        int count = 0;

        if (EnemyAttackData1.heal == true)
        { 
            count++;
        }
        if (EnemyAttackData2.heal == true) 
        { 
            count++;
        }
        if(EnemyAttackData3.heal == true)
        {
            count++;
        }
        if (EnemyAttackData4.heal == true)
        {
            count++;
        }

        return count;
    }

    AttackData pickHighestAttackDMG()
    {
        AttackData[] attackRanking = new AttackData[4] {EnemyAttackData1,EnemyAttackData2,EnemyAttackData3,EnemyAttackData4};

        bool swapped;
        for (int i = 0; i < attackRanking.Length - 1; i++)
        {
            swapped = false;

            for (int j = 0; j < attackRanking.Length - i - 1; j++)
            {
                if (attackRanking[j].attackDmg < attackRanking[j + 1].attackDmg)
                {
                    AttackData temp = attackRanking[j];
                    attackRanking[j] = attackRanking[j + 1];
                    attackRanking[j + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped)
                break; 
        }

        Debug.Log("Attack ranking: " + attackRanking[0] + ", " + attackRanking[1] + ", " + attackRanking[2] + ", " + attackRanking[3]);
        for (int i = 0;i < attackRanking.Length -1;i++)
        {
            if (enemyTotalDice >=  attackRanking[i].diceValue)
            {
                Debug.Log("enemy choose : " + attackRanking[i]);
                return attackRanking[i];
            }
        }
        return null;
    }

    bool checkWillIDie()
    {
        if (playerTotalDice >= playerAttackData1.diceValue)
        {
            if (enemyUnit.currentHP - playerAttackData1.attackDmg <= 0)
            {
                return true;
            }
        }

        if (playerTotalDice >= playerAttackData2.diceValue)
        {
            if (enemyUnit.currentHP - playerAttackData2.attackDmg <= 0)
            {
                return true;
            }
        }

        if (playerTotalDice >= playerAttackData3.diceValue)
        {
            if (enemyUnit.currentHP - playerAttackData3.attackDmg <= 0)
            {
                return true;
            }
        }

        if (playerTotalDice >= playerAttackData4.diceValue)
        {
            if (enemyUnit.currentHP - playerAttackData4.attackDmg <= 0)
            {
                return true;
            }
        }

        return false;

    }

    public void onSkipButton()
    {
        bool isPlayerDead = false;
        bool isEnemyDead = false;
        if (state != BattleState.ATTACKSELECT)
        {
            return;
        }
        skipRound = true;

        if (enemyAttackDecision() != null)
        {
            AttackData enemyAttack = enemyAttackDecision();

            if (enemyAttack.heal != true)
            {
                isPlayerDead = !playerUnit.isTakingDamage(enemyAttack);
                enemyTotalDice -= enemyAttack.diceValue;
                playerHUD.setHP(playerUnit.currentHP);
            }
            else
            {
                isEnemyDead = !enemyUnit.isTakingDamage(enemyAttack);
                enemyTotalDice -= enemyAttack.diceValue;
                enemyHUD.setHP(enemyUnit.currentHP);
            }
            enemyTotalDicerolltxt.text = "Total : " + enemyTotalDice;
        }

        if (!isPlayerDead && !isEnemyDead)
        {
            state = BattleState.ROLLDICE;
        }
        else if (isPlayerDead && !isEnemyDead)
        {
            state = BattleState.LOST;
        }
        else if (!isPlayerDead && isEnemyDead)
        {
            state = BattleState.WON;
        }
    }
}

