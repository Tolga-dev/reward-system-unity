using System;
using System.Collections;
using System.Globalization;
using So;
using UnityEngine;

namespace Controller
{
    [Serializable]
    public class RewardTimerController
    {
        private DailyRewards _dailyRewards;

        public bool isRewardReady = false;
        public int nextRewardIndex;

        public void Starter(DailyRewards dailyRewards)
        {
            _dailyRewards = dailyRewards;
            
            _dailyRewards.StopAllCoroutines ( );
            _dailyRewards.StartCoroutine ( CheckForRewards ( ) );
        }
        
        public IEnumerator CheckForRewards ( ) {
            while ( true ) {
                if ( !isRewardReady ) {
                    if (CanActiveReward())
                        ActivateReward ( );
                    else
                        DeActivateReward();
                }
                yield return new WaitForSeconds ( _dailyRewards.gameData.checkForRewardDelay );
            }
        }

        private bool CanActiveReward()
        {
            DateTime currentDatetime = DateTime.Now;
            DateTime rewardClaimDatetime = DateTime.Parse ( PlayerPrefs.GetString ( _dailyRewards.gameData.claimDateTime, currentDatetime.ToString (CultureInfo.InvariantCulture) ) );

            double elapsedHours = (currentDatetime - rewardClaimDatetime).TotalHours;

            return elapsedHours >= _dailyRewards.gameData.nextRewardDelay;
        }

        public void ActivateReward ( ) {
            isRewardReady = true;

            var rewardUI = _dailyRewards.rewardUI;
            rewardUI.noMoreRewardsPanel.SetActive ( false );
            rewardUI.rewardsNotification.SetActive ( true );

            var reward = _dailyRewards.gameData.rewards[nextRewardIndex];

            rewardUI.rewardImage.sprite = _dailyRewards.gameData[reward.currencyType].icon;
            rewardUI.rewardAmountText.text = $"+{reward.rewardAmount}";

        }
        public void DeActivateReward ( ) {
            isRewardReady = false;
            var rewardUI = _dailyRewards.rewardUI;
            rewardUI.noMoreRewardsPanel.SetActive ( true );
            rewardUI.rewardsNotification.SetActive ( false );
        }
    }
}