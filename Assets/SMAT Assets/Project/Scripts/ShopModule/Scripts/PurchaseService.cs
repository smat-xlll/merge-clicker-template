using SMAT.PointsSystem;
using System;
using UnityEngine;

namespace SMAT.ShopModule
{
    public class PurchaseService
    {
        private const string loggerName = nameof(PurchaseService);

        private Wallet wallet;


        public void Init(Wallet wallet)
        {
            this.wallet = wallet;
        }

        public bool TryPurchase(IOffer offer)

        {
            int price = offer.GetPrice();
            if (!wallet.TrySpend(offer.GetCurrencyType(), price))
            {
                LogNoMoney();
                return false;
            }

            Log($"Произошла покупка {offer.GetTitle()} за {price} {offer.GetCurrencyType()}");
            offer.GetPurchaseAction()?.Invoke(offer.GetId());
            
            return true;
        }
        public bool TryAdd(string currency, int amount) // TODO: Логирование
        {
            if (!wallet.TryAdd(currency, amount)) return true;
            else return false;
        }
        [Obsolete]
        public bool TryPurchase(string currency, int price) // TODO: Зарефакторить классы, которые используют этот метод
        {
            if (wallet.TrySpend(currency, price))
            {
                Log($"[Obsolete] Произошла покупка за {price} {currency}");
                return true;
            }
            else
            {
                LogNoMoney();
                return false;
            }
        }

        private void LogNoMoney() => Log("Недостаточно средств!");
        private void Log(object message) => Debug.Log($"[{loggerName}] {message}");
    }
}