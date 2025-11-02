using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SMAT.ShopModule
{
    [Serializable]
    public class ShopWindowUI : Page
    {
        [SerializeField] private ShopCardUI cardPrefab;
        [SerializeField] private TabButton categoryButtonPrefab;
        [SerializeField] private Transform contentParent;
        [SerializeField] private Transform categoryButtonsParent;
        [SerializeField] private Button exitButton;

        private PurchaseService purchaseService = new PurchaseService();
        private ShopCardUI[] createdCards;

        

        public void Init(ICatalogProvider catalogProvider, PurchaseService purchaseService) 
        {
            this.purchaseService = purchaseService;

            createdCards = CreateCards(catalogProvider.Load());
            ShowByCategory(createdCards[0].Category);

            CreateCategoryButtons(createdCards);

            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(() => {
                Debug.Log("Exit clicked");
                gameObject.SetActive(false);
            });
        }


        
        private void HideAll()
        {
            foreach (var item in createdCards)
            {
                item.gameObject.SetActive(false);
            }

        }

        private void CreateCategoryButtons(ShopCardUI[] cards)
        {
            Dictionary<string, Button> buttons = new Dictionary<string, Button>();
            foreach (var card in cards)
            {
                if (card.Category == null || buttons.ContainsKey(card.Category)) continue;

                TabButton button = Instantiate(categoryButtonPrefab, categoryButtonsParent);
                button.onClick.AddListener(() => ShowByCategory(card.Category));
                button.SetCategory(card.Category);
                buttons.Add(card.Category, button);
            }
        }
        private void ShowByCategory(string category)
        {
            HideAll();
            foreach (var cardUI in createdCards)
            {
                if (cardUI.Category == category){
                    cardUI.gameObject.SetActive(true);
                }
            }
        }
        private ShopCardUI[] CreateCards(IOffer[] offers)
        {
            ShopCardUI[] cards = new ShopCardUI[offers.Length];

            for (int i = 0; i < offers.Length; i++)
            {
                cards[i] = CreateCard(offers[i]);
            }

            return cards;
        }
        private ShopCardUI CreateCard(IOffer offer)
        {
            var card = Instantiate(cardPrefab, contentParent.transform);
            card.Init(offer, purchaseService);
            card.gameObject.SetActive(false);
            return card;
        }
    }

    public class TestTab
    {
        
    }
}
