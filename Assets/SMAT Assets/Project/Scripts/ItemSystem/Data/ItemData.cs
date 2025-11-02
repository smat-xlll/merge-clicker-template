using System;
using UnityEngine;

namespace ItemsSystem
{
    [System.Serializable]
    public class ItemData 
    {
        public string id;
        public string title;
        public string description;
        public string iconPath;
        public string currency = "coins";
        public string category;
        public int basePrice = 13;
        public int quantity = 1;
        public int amountForBuy = 1;
        public bool isConsumable = false;
        public bool isStackable = false;
        public bool isUpgradeable = false;
    }
}

