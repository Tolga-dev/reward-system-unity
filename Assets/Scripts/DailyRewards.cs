using System;
using System.Collections;
using System.Globalization;
using Controller;
using So;
using UI;
using Unity.VisualScripting;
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

	private void Initialize()
	{
	
		mainMenuUI.UpdateMetalsTextUI();
		mainMenuUI.UpdateCoinsTextUI();

		rewardUI.Buttons(OnClaimButtonClick);

		SetSaves();
	}

	private void OnClaimButtonClick()
	{
		var reward = gameData.rewards[rewardTimerController.nextRewardIndex];
		var currency = gameData[reward.currencyType];
		PlayRewardEffect(currency);
		
		currency.amount += reward.rewardAmount;

		mainMenuUI.UpdateMainMenu();

		rewardTimerController.nextRewardIndex++;
		if (rewardTimerController.nextRewardIndex > gameData.CurrencyCount)
			rewardTimerController.nextRewardIndex = 0;

		PlayerPrefs.SetInt(gameData.nextRewardIndex, rewardTimerController.nextRewardIndex);
		PlayerPrefs.SetString(gameData.claimDateTime, DateTime.Now.ToString(CultureInfo.InvariantCulture));

		rewardTimerController.DeActivateReward();
	}
	private void PlayRewardEffect(Currency currency)
	{
		var fx = Instantiate(currency.fx);
		var particle = fx.GetComponent<ParticleSystem>();
		particle.Play();
		Destroy(fx, particle.duration); // Clean up the effect after playing
	}
	private void SetSaves()
	{
		rewardTimerController.nextRewardIndex = PlayerPrefs.GetInt(gameData.nextRewardIndex, 0);
		if (string.IsNullOrEmpty(PlayerPrefs.GetString(gameData.claimDateTime)))
			PlayerPrefs.SetString(gameData.claimDateTime, DateTime.Now.ToString(CultureInfo.InvariantCulture));

	}

}