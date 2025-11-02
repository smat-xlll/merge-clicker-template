using SMAT.PointsSystem;
using SMAT.ShopModule;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EarnControl 
{
    private float permanentMultiplier = 1.0f;
    private float multiplier = 0.0f;
    private PurchaseService purchaseService;
    private string currency = "coins";

    public Action onClickEarn;


    public void Init(ShopBootstrap shopBootstrap)
    {
        purchaseService = shopBootstrap.PurchaseService;
    }


    public void ClickByMob(MobData mob)
    {
        float finalMultiplier = permanentMultiplier + multiplier;
        float totalCoins = finalMultiplier * mob.EarnAmount;
        int earnCoins = Mathf.RoundToInt(totalCoins);

        purchaseService.TryAdd(currency, earnCoins);

        onClickEarn?.Invoke();
    }
    public void SubtractMultiplier(float amount)
    {
        multiplier -= amount;
    }
    public void AddMultiplier(float amount)
    {
        multiplier += amount;
    }
}
