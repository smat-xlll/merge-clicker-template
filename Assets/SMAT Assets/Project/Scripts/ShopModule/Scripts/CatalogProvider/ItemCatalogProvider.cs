using ItemsSystem;
using System.Collections.Generic;
using UnityEngine;

namespace SMAT.ShopModule
{
    public class ItemCatalogProvider : ICatalogProvider
    {
        private ItemsDataProvider itemsDataProvider;
        private Inventory inventory;
        private string itemsSpritePath = "Items";


        public void Init(ItemsDataProvider itemsDataProvider, Inventory inventory) 
        {
            this.itemsDataProvider = itemsDataProvider;
            this.inventory = inventory;
        }

        public IOffer[] Load()
        {
            List<ItemData> itemsData = itemsDataProvider.Load(); 
            List<IOffer> offers = new List<IOffer>();
            foreach (var data in itemsData)
            {
                IOffer offer = CreateOffer(data);
                offers.Add(offer);
            }
            return offers.ToArray();
        }

        public IOffer CreateOffer(ItemData item)
        {
            IOffer offer = new SimpleOffer(item.id);
            offer.SetCurrency(item.currency);
            offer.SetTitle(item.title);
            offer.SetDescription(item.description);
            offer.SetCategory(item.category);

            Sprite icon = Resources.Load<Sprite>($"{itemsSpritePath}/{item.id}");
            offer.SetIcon(icon);

            offer.SetPrice(item.basePrice);

            PurchaseHandler onPurchase = new PurchaseHandler(AddToInventory);
            offer.SetPurchaseAction(onPurchase);

            return offer;
        }

        public void AddToInventory(string itemId)
        {
            if (inventory == null) Debug.LogWarning("Inventory is null");
            inventory.TryAdd(itemId);
        }
        
    }
}