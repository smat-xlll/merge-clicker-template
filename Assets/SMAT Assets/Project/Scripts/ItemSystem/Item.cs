using System.Collections;
using System.Diagnostics;

namespace ItemsSystem
{

    public delegate void ItemHandler(Item item);
    public class Item
    {
        public Item(ItemData data)
        {
            id = data.id;
            isStackable = data.isStackable;
            isConsumable = data.isConsumable;   
            isUpgradeable = data.isUpgradeable;
            quantity = data.quantity;
        }

        private string id;
        private bool isConsumable;
        private bool isUpgradeable;
        private bool isStackable;
        private int quantity = 1;

        public int GetQuantity() => quantity;
        public void Add(int amount) => quantity += amount;
        public string Id => id;
        public ItemHandler onUsed;
        public bool IsConsumable => isConsumable;
        public bool IsUpgradeable => isUpgradeable;
        public bool IsStackable => isStackable;
    }

    public class PickupItem
    {
        public void Pickup(Inventory inventory, Item item)
        {
            inventory.TryAdd(item);
        }
    }

}

