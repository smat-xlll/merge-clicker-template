using System;
using System.Collections.Generic;
using UnityEngine;

namespace ItemsSystem
{
    [Serializable]
    public class ItemSystemBootstrap
    {
        [SerializeField] private ItemsDataProvider dataProvider;
        [SerializeField] private Inventory inventory;

        private List<ItemData> allItems;

        public List<ItemData> GetAllItems() => allItems;
        public ItemsDataProvider ItemsDataProvider => dataProvider;
        public Inventory Inventory => inventory;


        public void Init() 
        {
            allItems = dataProvider.Load();
            InitInventory();
        }

        private void InitInventory()
        {
            inventory = new Inventory();
            inventory.Init(dataProvider.LoadDatabase());
        }
    }
}

