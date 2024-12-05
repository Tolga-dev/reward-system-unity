using System;
using So;
using TMPro;
using UnityEngine;

namespace UI
{
    [Serializable]
    public class MainMenuUI
    {
        public GameDatabase gameDatabase;
        
        [SerializeField] public TextMeshProUGUI metalsText;
        [SerializeField] public TextMeshProUGUI coinsText;

        public void UpdateMainMenu()
        {
            UpdateMetalsTextUI();
            UpdateCoinsTextUI();
        }
        public void UpdateMetalsTextUI ()
        {
            metalsText.text = gameDatabase[CurrencyType.Metal].amount.ToString();
        }

        public void UpdateCoinsTextUI ( ) {
            coinsText.text = gameDatabase[CurrencyType.Coin].amount.ToString();
        }

    }
    
}