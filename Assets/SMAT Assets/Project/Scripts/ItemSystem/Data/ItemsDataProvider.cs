using System;
using System.Collections.Generic;
using UnityEngine;

namespace ItemsSystem
{
    [Serializable]
    public class ItemsDataProvider
    {
        private string path = "Assets/SMAT Assets/Project/Data/items.json";


        public List<ItemData> Load()
        {
            return LoadDatabase().items;
        }

        public ItemDatabase LoadDatabase() => JsonUtils.LoadFromJson<ItemDatabase>(path);
    }
}

