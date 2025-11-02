using AbilitySystem;
using ItemsSystem;
using SMAT.ShopModule;
using System;
using UnityEngine;



[Serializable]
public class GameBootstrap
{
    [SerializeField] private ObjectPool bulletPool;
    [SerializeField] private ObjectPool battleMobPool;
    [SerializeField] private Call call;
    [SerializeField] private ShopBootstrap shopBootstrap;
    [SerializeField] private ItemSystemBootstrap itemSystemBootstrap;


    private MobControl _mobControl;
    private GameProgress _gameProgress;
    private EarnControl _earnControl;
    private SaveSystem _saveSystem;
    private AbilityManager abilityManager;


    public void InitAll(Game game, MobControl mobControl, GameProgress gameProgress, 
        EarnControl earnControl, SaveSystem saveSystem, Battle battle, AbilityManager abilityManager)
    {
        _gameProgress = gameProgress;

        itemSystemBootstrap.Init();
        shopBootstrap.Init(itemSystemBootstrap);

        _earnControl = earnControl;
        _earnControl.Init(shopBootstrap);


        _mobControl = mobControl;
        mobControl.Init(shopBootstrap, _earnControl);

        call.Init(mobControl);

        _saveSystem = saveSystem;
        _saveSystem.Init(mobControl);

        battleMobPool.Init();
        bulletPool.Init();

        this.abilityManager = abilityManager;
    }
    public void UninitAll()
    {
        _mobControl.Uninit();

    }
}