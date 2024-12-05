using System;
using System.Collections;
using System.Globalization;
using Controller;
using So;
using UI;
using UnityEngine;
using UnityEngine.Serialization;

public class DailyRewards : MonoBehaviour
{
	[Header("Controllers")] public RewardTimerController rewardTimerController;

	[Header("UI")] public MainMenuUI mainMenuUI;
	public RewardUI rewardUI;

	[Header("Rewards Database")] 
	[SerializeField] public GameDatabase gameData;

	public void Start()
	{
		Initialize();
		rewardTimerController.Starter(this);
	}

	public void Initialize()
	{
	
		mainMenuUI.UpdateMetalsTextUI();
		mainMenuUI.UpdateCoinsTextUI();

		rewardUI.Buttons(OnClaimButtonClick);

		SetSaves();
	}
	
	public void OnClaimButtonClick()
	{
		var reward = gameData.rewards[rewardTimerController.nextRewardIndex];
		var currency = gameData[reward.currencyType];
		var fx = Instantiate(currency.fx);
		var particle = fx.GetComponent<ParticleSystem>();
		
		
		currency.amount += reward.rewardAmount;
		particle.Play();
		Destroy(fx, particle.duration);

		mainMenuUI.UpdateMainMenu();

		rewardTimerController.nextRewardIndex++;
		if (rewardTimerController.nextRewardIndex >= gameData.CurrencyCount)
			rewardTimerController.nextRewardIndex = 0;

		PlayerPrefs.SetInt("Next_Reward_Index", rewardTimerController.nextRewardIndex);
		PlayerPrefs.SetString("Reward_Claim_Datetime", DateTime.Now.ToString(CultureInfo.InvariantCulture));

		rewardTimerController.DeActivateReward();
	}

	private void SetSaves()
	{
		rewardTimerController.nextRewardIndex = PlayerPrefs.GetInt("Next_Reward_Index", 0);
		if (string.IsNullOrEmpty(PlayerPrefs.GetString("Reward_Claim_Datetime")))
			PlayerPrefs.SetString("Reward_Claim_Datetime", DateTime.Now.ToString(CultureInfo.InvariantCulture));

	}

}