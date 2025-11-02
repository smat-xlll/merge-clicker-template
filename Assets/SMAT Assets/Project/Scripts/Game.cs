using AbilitySystem;
using ItemsSystem;
using SMAT.ShopModule;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class Game : MonoBehaviour
{
    private static Game instance;

    [SerializeField] private GameBootstrap bootstrap;
    [SerializeField] private MobControl mobControl;
    [SerializeField] private EarnControl earnControl;
    [SerializeField] private Battle battleControl;
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private ClickEnhancer clickEnhancer;
    [Space]
    [SerializeField] private MiniScene tutorialScene, mainScene, battleScene;


    private GameProgress progress = new GameProgress();
    private AbilityManager abilityManager;
    // private Coroutine battleRoutine;

    public static Game Instance => instance;
    public static GameProgress Progress => instance.progress;
    public static MobControl MobsControl => instance.mobControl;
    public static EarnControl Earn => instance.earnControl;
    // public static SaveSystem Save => instance.saveSystem;


    private void Awake()
    {
        if (instance == null) instance = this;
        else LogError("Two instances");

        List<Ability> abilities = new()
        {
            new EarnAbility("earn", earnControl)
        };
        abilityManager = new AbilityManager(abilities);

        bootstrap.InitAll(this, mobControl, progress, earnControl, saveSystem, battleControl, abilityManager);
        battleControl.Init(this, mobControl); // HACK: Придумать что то с bootstrap'ом, сейчас класс Game и Bootstrap немного смешаны
        clickEnhancer.Init(earnControl);// сейчас понял, что под каждую систему нужно ставить свою точку входа. TODO: Отрефакторить класс Game


        Load();
    }
    private void OnDisable()
    {
        Save();
    }
    private void OnDestroy()
    {
        bootstrap.UninitAll();
        battleControl.Uninit(); 
        

    }
    private void Start()
    {
 //       StartBattles();
    }



    public static void Save() => instance.saveSystem.Save(Progress);
    public static void Load() => instance.saveSystem.Load(Progress);

/*
    private void StartBattles()
    {
        if (battleRoutine != null) StopCoroutine(battleRoutine);
        battleRoutine = StartCoroutine(BattleRoutine());
    }
    private IEnumerator BattleRoutine()
    {
        battleControl.WaitAttack(this);
        yield return new WaitUntil(() => battleControl.PlayerIsAttacking);
        // battleControl.StartBattle(this);
    }
*/

    private void LogError(object message) => Debug.LogError(message);
}

