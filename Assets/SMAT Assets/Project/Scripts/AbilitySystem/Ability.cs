using System.Collections;
using UnityEngine;

namespace AbilitySystem
{
    public class Ability
    {
        public string id;

        protected float permanentMultiplier = 0f;
        protected float timeMultiplier = 0f;

    
        public Ability(string id) => this.id = id;
        public bool PermanentUpgrade(float multiplier)
        {
            return OnPermanentUpgraded(multiplier);           
        }
        public IEnumerator UpgradeForTime(float time, float multiplier)
        {
            OnTimeUpgradeStarted(multiplier);

            yield return new WaitForSeconds(time);

            OnTimeUpgradeExpired(multiplier);
        }

        protected virtual bool OnTimeUpgradeStarted(float multiplier) { timeMultiplier += multiplier; return true; }
        protected virtual bool OnTimeUpgradeExpired(float multiplier) { timeMultiplier -= multiplier; return true; }
        protected virtual bool OnPermanentUpgraded(float multiplier) { permanentMultiplier += multiplier; return true; }
    }
}