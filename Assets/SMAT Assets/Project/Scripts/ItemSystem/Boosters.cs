/*using System;
using System.Diagnostics;

namespace ItemsSystem
{
    public class TempStrengthBooster : IBooster, IConsumable
    {
        private AbilityControl abilityControl;
        private TempStrengthBoosterData data;
        

        public void Init(AbilityControl abilityControl)
        {
            this.abilityControl = abilityControl;
        }

        public void Boost()
        {
            TimeBoost boost = new TimeBoost();
            boost.seconds = data.durationInSeconds;
            boost.multiplier = data.baseMultiplier;

            abilityControl.StrengthTimeBoost(new TimeBoost());
        }

        public int GetQuantity()
        {
            throw new NotImplementedException();
        }

        public void Add(int quantity)
        {
            throw new NotImplementedException();
        }

        public void Set(int quantity)
        {
            throw new NotImplementedException();
        }

        public bool TryConsume(int quantity)
        {
            throw new NotImplementedException();
        }
    }
    public class InfinityStrengthBooster : IBooster, IUpgradeable
    {
        private InfinityStrengthBoosterData data;
        private AbilityControl abilityControl;
        private int currentLevel;
        private int maxLevel;

        public void Init()
        {
            currentLevel = data.startLevel;
            maxLevel = data.maxLevel;
        }

        public void Boost()
        {
            abilityControl.InfinityEarnBoost(data.baseMultiplier);
        }

        public int GetCurrentLevel() => currentLevel;
        public int GetMaximumLevel() => maxLevel;

        public bool TryUpgrade(int levels)
        {
            if (currentLevel == maxLevel)
            {
                UnityEngine.Debug.Log("Level already is maximum!");
                return false;
            }
            if (currentLevel + levels > maxLevel)
            {
                currentLevel = maxLevel;
                UnityEngine.Debug.Log("Upgraded!");
                return true;
            }

            currentLevel += levels;
            UnityEngine.Debug.Log("Upgraded!");
            return true;
        }
    }
}

*/