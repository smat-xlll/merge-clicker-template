using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;





[Serializable]
public class BattleRound
{
    private const int maxEnemyAmount = 5;

    [SerializeField] private ObjectPool battleMobPool, bulletPool;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private GameObject[] disableObjects;
    [SerializeField] private GameObject[] enableObjects;
    [SerializeField] private ScreenPlacer screenPlacer;
    [SerializeField] private GameObject battleBackground, mergeBackground;

    private MobControl mobControl;
    private List<BattleMob> playerMobs, enemyMobs;
    private bool isRemovingAllMobs = false;

    public bool IsRemovingAllMobs => isRemovingAllMobs;


    public void Start(Mob[] playerTeam, MobControl mobControl, MonoBehaviour context)
    {
        this.mobControl = mobControl;

        SetMergeActive(false);

        playerMobs = SpawnPlayerTeam(playerTeam);
        enemyMobs = SpawnEnemyTeam();

        ChangeBackground(true);

        context.StartCoroutine(BattleRoutine());
    }

    public void RemovePlayerMob(BattleMob removedMob)
    {
        if (!playerMobs.Contains(removedMob))
        {
            Log("Mob already removed");
            return;
        }

        battleMobPool.ReturnToPool(removedMob.gameObject);
        playerMobs.Remove(removedMob);
    }
    public void RemoveEnemyMob(BattleMob removedMob)
    {
        if (!enemyMobs.Contains(removedMob))
        {
            Log("Mob already removed");
            return;
        }

        battleMobPool.ReturnToPool(removedMob.gameObject);
        enemyMobs.Remove(removedMob);
    }
    public void AddPlayerStrength(float multiplier)
    {
        foreach (var mob in playerMobs)
        {
            mob.AddStrength(multiplier);
        }
    }
    public void SubtractPlayerStrength(float multiplier)
    {
        foreach (var mob in playerMobs)
        {
            mob.RemoveStrength(multiplier);
        }
    }
    public void AddPlayerHealth(int amount)
    {
        foreach (var mob in playerMobs)
        {
            mob.AddHealth(amount);
        }
    }

    private void ChangeBackground(bool toBattle)
    {
        battleBackground.SetActive(toBattle);
        mergeBackground.SetActive(!toBattle);
    }
    private List<BattleMob> SpawnEnemyTeam() // TODO: Поработать над балансом 
    {
        int playerMaxLevel = GetMaximumLevel(playerMobs);
        int amount = UnityEngine.Random.Range(1, maxEnemyAmount);

        List<BattleMob> team = new List<BattleMob>();
        for (int i = 0; i < amount; i++)
        {
            int level = UnityEngine.Random.Range(0, playerMaxLevel);
            MobData data = mobControl.GetDataByLevel(level);
            var spawnedMob = SpawnBattleMob(data, true);
            PlaceInRightView(spawnedMob.transform);
            team.Add(spawnedMob);
        }

        return team;
    }
    private List<BattleMob> SpawnPlayerTeam(Mob[] mobs) 
    {
        List<BattleMob> team = new List<BattleMob>();
        foreach (var mobData in mobs)
        {
            var spawnedMob = SpawnBattleMob(mobData.Data, false);
            PlaceInLeftView(spawnedMob.transform);
            team.Add(spawnedMob);
        }
        return team;
    }
    private BattleMob SpawnBattleMob(MobData data, bool isEnemy) // TODO: Исправить баг - метод рождает бессмертных мобов
    {
        if (battleMobPool.Get().TryGetComponent(out BattleMob spawnedMob))
        {
            spawnedMob.Init(battleMobPool, mobControl, bulletPool, this);
            spawnedMob.Set(data, isEnemy);
            return spawnedMob;
        }
        else
        {
            LogError("BattleMob component not found");
            return null;
        }
    }
    private void PlaceInRightView(Transform objTransform) // TODO: Мобов закрывает инвентарь бустов
    {
        screenPlacer.PlaceRight(objTransform);
    }
    private void PlaceInLeftView(Transform objTransform) // TODO: Мобов закрывает инвентарь бустов
    {
        screenPlacer.PlaceLeft(objTransform);
    }
    private int GetMaximumLevel(List<BattleMob> mobs)
    {
        int number = 0;
        foreach (var m in mobs)
        {
            int level = mobControl.GetLevel(m.Data);

            if (level > number) number = level;
        }
        return number;
    }
    private IEnumerator BattleRoutine()
    {
        bool playerIsAttacking = UnityEngine.Random.Range(0, 2) == 1;

        while (true) // пока не останется мобов у какой либо команды (условие в теле)
        {
            if (enemyMobs.Count <= 0)
            {
                Win();
                break;
            }
            if (playerMobs.Count <= 0)
            {
                Lose();
                break;
            }

            Log("Next step. Player is attacking = " + playerIsAttacking);
            if (playerIsAttacking)
            {
                PlayerAttack();
                playerIsAttacking = false;
            }
            else
            {
                EnemyAttack();
                playerIsAttacking = true;
            }

            Log($"Waiting {attackCooldown}");
            yield return new WaitForSeconds(attackCooldown);
        }

        Log("Battle ended");
    } 
    private void PlayerAttack() => MobsAttack(playerMobs, enemyMobs);
    private void EnemyAttack() => MobsAttack(enemyMobs, playerMobs);
    private void SetMergeActive(bool active)
    {
        foreach (var ui in disableObjects)
        {
            ui.SetActive(active);
        }
        foreach(var ui in enableObjects)
        {
            ui.SetActive(!active);
        }
    }
    private void MobsAttack(List<BattleMob> attackingTeam, List<BattleMob> attackedTeam)
    {
        BattleMob attackedMob = GetRandomMob(attackedTeam);

        foreach (var mob in attackingTeam)
        {
            mob.Attack(attackedMob);
        }
    }
    private BattleMob GetRandomMob(List<BattleMob> team)
    {
        int number = UnityEngine.Random.Range(0, team.Count);
        return team[number];
    }
    private void Win()
    {
        Log("Player winned!");
        EndBattle();
    }
    private void Lose()
    {
        Log("Player losed!");
        EndBattle();
    }
    private void EndBattle()
    {
        ChangeBackground(false);
        RemoveAllBattleMobs();
        SetMergeActive(true);
    }
    private void RemoveAllBattleMobs()
    {
        isRemovingAllMobs = true;

        foreach (var mob in enemyMobs)
        {
            battleMobPool.ReturnToPool(mob.gameObject);
        }
        foreach (var mob in playerMobs)
        {
            battleMobPool.ReturnToPool(mob.gameObject);
        }

        enemyMobs.Clear();
        playerMobs.Clear();

        isRemovingAllMobs = false;
    }

    /*    private Mob[] GetEnemyTeam()
        {
            return enemyPool;
        }
    */
    private void LogError(object message) => Debug.LogError(message);
    private void Log(object message) => Debug.Log($"[{GetType().Name}] {message}");
}
