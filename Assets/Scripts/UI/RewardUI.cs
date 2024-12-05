using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
    [Serializable]
    public class RewardUI
    {
        [SerializeField] public GameObject rewardsCanvas;
        [SerializeField] public Button openButton;
        [SerializeField] public Button closeButton;
        [SerializeField] public Image rewardImage;
        [SerializeField] public TextMeshProUGUI rewardAmountText;
        [SerializeField] public Button claimButton;
        [SerializeField] public GameObject rewardsNotification;
        [SerializeField] public GameObject noMoreRewardsPanel;

        public void Buttons(UnityAction onClaimButtonClick)
        {
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OnOpenButtonClick);

            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(OnCloseButtonClick);

            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(onClaimButtonClick);
         
        }
        
        public void OnOpenButtonClick ( ) {
            rewardsCanvas.SetActive ( true );
        }

        public void OnCloseButtonClick ( ) {
            rewardsCanvas.SetActive ( false );
        }
    }


    
}