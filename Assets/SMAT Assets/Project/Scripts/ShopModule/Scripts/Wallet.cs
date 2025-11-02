using SMAT.PointsSystem;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SMAT.ShopModule
{
    public class Wallet // TODO: Add logging
    {
        private Dictionary<string, Points> balances = new Dictionary<string, Points>();


        public void Init()
        {
            balances.Add("coins", new Points());
            balances.Add("diamonds", new Points());
        }

        public Points GetCurrency(string currency) => balances[currency];
        public bool TryAdd(string currency, int amount)
        {
            if (balances[currency] == null) throw new ArgumentNullException($"Balance[{currency}] in wallet == null");
            return balances[currency].TryAdd(amount);
        }
        public bool TrySpend(string currency, int amount)
        {
            balances.TryGetValue(currency, out var balance);
            if (balance == null) UnityEngine.Debug.Log($"Balance[{currency}] in wallet == null");
            return balances[currency].TrySubtract(amount);
        }
    }
}