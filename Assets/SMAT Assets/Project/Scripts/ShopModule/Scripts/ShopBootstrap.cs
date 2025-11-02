using ItemsSystem;
using System;
using UnityEngine;

namespace SMAT.ShopModule
{
    [Serializable]
    public class ShopBootstrap
    {
        [SerializeField] private ShopWindowUI shopWindowUI;
        [SerializeField] private CurrencyUI[] currencyUIs;

        private ItemCatalogProvider itemCatalogProvider = new ItemCatalogProvider();
        private PurchaseService purchaseService = new PurchaseService();
        private Wallet wallet = new Wallet();

        public PurchaseService PurchaseService => purchaseService;


        public void Init(ItemSystemBootstrap itemSystemBootstrap) 
        {
            ItemsDataProvider itemsDataProvider = itemSystemBootstrap.ItemsDataProvider;
            Inventory inventory = itemSystemBootstrap.Inventory;


            wallet.Init();
            purchaseService.Init(wallet);

            foreach (var currency in currencyUIs)
            {
                currency.Init(wallet);
            }



            itemCatalogProvider.Init(itemsDataProvider, inventory);
            shopWindowUI.Init(itemCatalogProvider, purchaseService);
        }
        public void Uninit()
        {
            foreach (var currency in currencyUIs)
            {
                currency.Uninit();
            }
        }
    }
}