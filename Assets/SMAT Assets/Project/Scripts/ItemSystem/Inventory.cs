using System.Collections.Generic;
using UnityEngine;

namespace ItemsSystem
{
    public class Inventory
    {
        private ItemDatabase database;
        private List<Item> itemsInInventory = new List<Item>();

        public List<Item> Items => itemsInInventory;


        public void Init(ItemDatabase database)
        {
            this.database = database;

        }

        public bool TryAdd(Item newItem)
        {
            Item itemInInventory = FindItemInInventory(newItem.Id);

            if (itemInInventory == null)
            {
                itemsInInventory.Add(newItem);
                Debug.Log($"Предмет {newItem.Id} добавлен в инвентарь в количестве {newItem.GetQuantity()}! Всего в инвентаре: {newItem.GetQuantity()}");
                return true;
            }
            else if (!newItem.IsStackable)
            {
                Debug.LogWarning($"Item with {newItem.Id} already in inventory!");
                return false;
            }

            itemInInventory.Add(newItem.GetQuantity());
            Debug.Log($"Предмет {newItem.Id} добавлен в инвентарь в количестве {newItem.GetQuantity()}! Всего в инвентаре: {itemInInventory.GetQuantity()}");
            return true;
        }
        public bool TryAdd(string itemId)
        {
            Item foundItem = FindItem(itemId);

            if (foundItem != null)
            {
                return TryAdd(foundItem);
            }

            return false;
        }
        public bool TryUse(Item item)
        {
            IUseable useableItem = item as IUseable;
            if (useableItem != null)
            {
                return useableItem.TryUse();
            }
            else return false;
        }
        public bool TryConsume(Item item, int amount)
        {
            IConsumable consumableItem = item as IConsumable;

            if (consumableItem == null) return false;

            return consumableItem.TryConsume(amount);
        }

        private Item FindItemInInventory(string itemId)
        {
            foreach (var item in itemsInInventory)
            {
                if (item.Id == itemId)
                {

                    Item foundItem = item;
                    Debug.Log($"Item with id: '{itemId}' found in inventory!");
                    return foundItem;
                }
            }
            return null;
        }
        private Item FindItem(string itemId)
        {
            foreach (var item in database.items)
            {
                if (item.id == itemId)
                {
                    Item foundItem = new Item(item);
                    Debug.Log($"Item with id: '{itemId}' found!");
                    Debug.Log("Item is stackable: " +  foundItem.IsStackable);
                    return foundItem;
                }
            }

            Debug.LogWarning($"Item with id: '{itemId}' not found!");
            return null;
        }
    }
}

