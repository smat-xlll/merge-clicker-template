using SMAT.PointsSystem;
using SMAT.ShopModule;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private string currencyName = "coins";

    private TextMeshProUGUI amountTextUI;
    private Points currency;


    public void Init(Wallet wallet)
    {
        currency = wallet.GetCurrency(currencyName);
        amountTextUI = GetComponent<TextMeshProUGUI>();

        currency.onAmountChanged += OnAmountChanged;
        Refresh();
    }
    public void Uninit()
    {
        currency.onAmountChanged -= OnAmountChanged;
    }


    public void Refresh()
    {
        amountTextUI.text = currency.Amount.ToShortMetric();
    }


    private void OnAmountChanged(int score)
    {
        amountTextUI.text = score.ToShortMetric();
    }

}
