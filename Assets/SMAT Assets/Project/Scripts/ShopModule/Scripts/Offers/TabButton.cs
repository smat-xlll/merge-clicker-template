using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SMAT.ShopModule
{
    public class TabButton : Button
    {
        private TextMeshProUGUI textUI;

        protected override void Awake()
        {
            base.Awake();
            textUI = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void SetCategory(string categoryName)
        {
            textUI.text = categoryName;
        }
    }
}