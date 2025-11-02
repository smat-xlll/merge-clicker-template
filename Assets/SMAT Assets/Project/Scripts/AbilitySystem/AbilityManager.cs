
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AbilitySystem
{
    public class AbilityManager
    {
        private Dictionary<string, Ability> abilities = new();

        public AbilityManager(IEnumerable<Ability> abilities) 
        {
            foreach (var ab in abilities)
                this.abilities[ab.id] = ab;
        }

        public T Get<T>(string id) where T : Ability
            => abilities[id] as T;

        public bool TryPermanentUpgrade(string id, float multiplier)
            => abilities.TryGetValue(id, out var ab) && ab.PermanentUpgrade(multiplier);
        public bool TryTimeUpgrade(MonoBehaviour context, string id, float time, float multiplier)
        {
            if (!abilities.TryGetValue(id, out var ab)) return false;
            context.StartCoroutine(ab.UpgradeForTime(time, multiplier));
            return true;
        }
    }
}