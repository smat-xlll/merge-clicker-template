using SMAT.PointsSystem;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SMAT.ShopModule
{
    public class SimpleOffer : IOffer
    {
        private string purchaseId;
        private string title;
        private string description;
        private int basePrice;
        private Sprite icon;
        private string currency;
        private PurchaseHandler onPurchase;
        private string category;


        public SimpleOffer(string purchaseId, string title, string description, int basePrice, Sprite icon, string currency, PurchaseHandler onPurchase, string category)
        {
            this.purchaseId = purchaseId;
            this.title = title;
            this.description = description;
            this.basePrice = basePrice;
            this.icon = icon;
            this.currency = currency;
            this.onPurchase = onPurchase;
            this.category = category;
        }

        public SimpleOffer(string purchaseId)
        {
            this.purchaseId = purchaseId;
        }

        public string GetId() => purchaseId;
        public int GetPrice() => basePrice;
        public string GetTitle() => title;
        public string GetDescription() => description;
        public Sprite GetIcon() => icon;
        public string GetCurrencyType() => currency;
        public PurchaseHandler GetPurchaseAction() => onPurchase;
        public string GetCategory() => category;

        
        public void SetCategory(string  category) { this.category = category; }
        public void SetCurrency(string currencyType) => currency = currencyType;
        public void SetPurchaseAction(PurchaseHandler onPurchase) => this.onPurchase = onPurchase;
        public void SetTitle(string titleText) => title = titleText;
        public void SetDescription(string descriptionText) => description = descriptionText;
        public void SetIcon(Sprite sprite) => icon = sprite;
        public void SetPrice(int basePrice) => this.basePrice = basePrice;

    }
}