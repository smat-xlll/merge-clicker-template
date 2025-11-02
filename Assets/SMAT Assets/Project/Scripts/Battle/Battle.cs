using SMAT.PointsSystem;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

[Serializable]
public class Battle
{
    [SerializeField] private EnemyAttacking enemyAttacking;
    [SerializeField] private MobSelector mobSelector;
    [SerializeField] private BattleRound round;
    [SerializeField] private AcceptPanel acceptPanel;

   public BattleRound Round => round;


    public void Init(MonoBehaviour context, MobControl mobControl)
    {
        mobSelector.Init(mobControl, round, acceptPanel);
        enemyAttacking.Init(context, mobSelector, mobControl);
        
    }
    public void Uninit()
    {
        enemyAttacking.Uninit();
    }

/*    [SerializeField] private int pointsOnWin = 3;
    [SerializeField] private int pointsOnLose = 1;

    private Points cups;
    private MobControl mobControl;
    private Coroutine attackWaitingRoutine;
    private bool playerIsAttacking = false;

    public bool PlayerIsAttacking => playerIsAttacking;


    public void Init(MobControl mobControl, Points cups)
    {
        this.mobControl = mobControl;
        this.cups = cups;
    }


    public void WaitAttack(MonoBehaviour context)
    {
        attackWaitingRoutine = context.StartCoroutine(AttackWaitingRoutine());
    }
    private IEnumerator AttackWaitingRoutine()
    {
        remainingTextUI.gameObject.SetActive(true);

        float seconds = attackInterval;
        while (seconds > 0)
        {
            RefreshRemainingText(seconds);
            yield return new WaitForSeconds(1);
            seconds -= 1;
        }

        remainingTextUI.gameObject.SetActive(false);

        playerIsAttacking = true;
        attackWaitingRoutine = null;
    }
    private void RefreshRemainingText(float amount)
    {
        remainingTextUI.text = remainingString.text + Mathf.RoundToInt(amount).ToString();
    }
    private void ChooseMobs()
    {

    }
    private void StartBattle()
    {

    }
    private IEnumerator BattleRoutine()
    {
        yield return new WaitForSeconds(1);
    }
    private void WinBattle()
    {
        cups.TryAdd(pointsOnWin);
    }
    private void LoseBattle()
    {
        cups.TryAdd(pointsOnLose);
    }
*/}
