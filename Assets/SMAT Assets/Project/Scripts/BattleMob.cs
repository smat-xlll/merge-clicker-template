using UnityEngine;
using SMAT.PointsSystem;
using UnityEditor.VersionControl;
using System.Collections.Generic;



public class BattleMob : MonoBehaviour
{
    [SerializeField] private MobAttackLogic attackLogic;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private PointsBarUI healthBarUI;

    private Points health = new Points();
    private ObjectPool battleMobPool;
    private MobData mobData;
    private MobControl mobControl;
    private int baseHealth = 10;
    private BattleRound round;
    private bool isEnemy;
    private float damageMultiplier = 1.0f;

    public Points Health => health;
    public MobData Data => mobData;


    public void Init(ObjectPool battleMobPool, MobControl mobControl, ObjectPool bulletPool, BattleRound round) 
    {
        this.battleMobPool = battleMobPool;
        this.mobControl = mobControl;
        this.round = round;

        attackLogic.Init(bulletPool);
        health.onLoweringMinimum += Death;
        healthBarUI.Init(health);
    }
    public void Uninit()
    {
        health.onLoweringMinimum -= Death;
    }

    public void Set(MobData mobData, bool isEnemy)
    {
        this.mobData = mobData;
        this.isEnemy = isEnemy;

        int level = mobControl.GetLevel(mobData);

        int maxHealth = level * baseHealth;
        health.TrySetMax(maxHealth);
        health.Set(maxHealth);
        spriteRenderer.sprite = mobData.Sprite;
    }
    public void Attack(BattleMob mob) => attackLogic.Attack(mob, Mathf.RoundToInt(mobControl.GetLevel(mobData) * damageMultiplier), transform.position); // HACK: Сила удара равна уровню моба
    public void AddStrength(float multiplier) => damageMultiplier += multiplier;
    public void RemoveStrength(float multiplier) => damageMultiplier -= multiplier;
    public void AddHealth(int amount) => health.Add(amount);

    private void Death(int score)
    {
        if (round.IsRemovingAllMobs == true) return;
        if (isEnemy) round.RemoveEnemyMob(this);
        else round.RemovePlayerMob(this);
    }

    private void LogWarning(object message) => UnityEngine.Debug.LogWarning(message);
}
