using System;
using UnityEngine;
using UnityEngine.UI;

namespace SMAT.ShopModule
{
    public interface IOffer
    {
        string GetId();
        string GetTitle();
        string GetDescription();
        Sprite GetIcon();
        string GetCurrencyType();
        int GetPrice();
        string GetCategory();

        void SetCategory(string category);
        void SetTitle(string titleText);
        void SetDescription(string descriptionText);
        void SetIcon(Sprite sprite);
        void SetPrice(int basePrice);
        void SetCurrency(string currencyType);

        void SetPurchaseAction(PurchaseHandler onPurchase);
        PurchaseHandler GetPurchaseAction();

    }
}