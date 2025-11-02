using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SMAT.ShopModule
{
    public class ShopCardUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleTMP;
        [SerializeField] private TextMeshProUGUI descriptionTMP;
        [SerializeField] private TextMeshProUGUI priceTMP;
        [SerializeField] private Button buyButton;
        [SerializeField] private Image icon;

        private PurchaseService purchaseService;
        private IOffer offer;
        private string category;
        

        public void Init(IOffer offer, PurchaseService purchaseService)
        {
            this.offer = offer;
            this.purchaseService = purchaseService;
            this.category = offer.GetCategory();

            buyButton.onClick.AddListener(TryBuy);

            Refresh();
        }

        public string Category => category;

        private void Uninit()
        {
            buyButton?.onClick.RemoveListener(TryBuy);
        }
        private void OnDestroy()
        {
            Uninit();
        }

        private void Refresh()
        {
            if (titleTMP) titleTMP.text = offer.GetTitle();
            if (descriptionTMP) descriptionTMP.text = offer.GetDescription();
            if (priceTMP) priceTMP.text = offer.GetPrice().ToString();
            if (icon) icon.sprite = offer.GetIcon();
        }
        private void TryBuy()
        {
            purchaseService.TryPurchase(offer);
        }

#if UNITY_EDITOR
        [ContextMenu("Get Components In Children")]
        public void GetComponentsInChildren()
        {
            buyButton = GetComponentInChildren<Button>();
            icon = GetComponentInChildren<Image>();

            var texts = GetComponentsInChildren<TextMeshProUGUI>();

            titleTMP = texts.FirstOrDefault(c => c.name.ToLower().Contains("title"));
            descriptionTMP = texts.FirstOrDefault(c => c.name.ToLower().Contains("description"));
        }
    }
#endif
}