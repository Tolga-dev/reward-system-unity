using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace So
{
	[CreateAssetMenu ( fileName = "CurrencyDb", menuName = "Daily Currency System/Currencys Database" )]
	public class GameDatabase : ScriptableObject {
		
		[SerializeField] public double nextRewardDelay = 23f;
		[SerializeField] public float checkForRewardDelay = 5f;
		
		public Currency[] currencies;
		public Reward[] rewards;

		public int CurrencyCount => currencies.Length;
	
		public Currency this[CurrencyType currencyType]
		{
			get
			{
				return currencies.FirstOrDefault(reward => reward.currencyType == currencyType);
			}
			
		}


		private void LoadData()
		{
			foreach (var currency in currencies)
			{
				currency.amount = PlayerPrefs.GetInt(currency.currencyName, 0);
			}
		}
		private void SaveData(Currency key, int value)
		{
			PlayerPrefs.SetInt(key.currencyName, value);
			PlayerPrefs.Save(); // Ensure changes are saved to disk
		}
	

	}

	public enum CurrencyType
	{
		Metal,
		Coin,
	}

	[Serializable]
	public class Reward
	{
		public CurrencyType currencyType;
		public int rewardAmount;
	}
	
	[Serializable] 
	public class Currency
	{
		public CurrencyType currencyType;
		public int amount;
		public string currencyName;
	
		[SerializeField] public Sprite icon;
		[SerializeField] public GameObject fx;
	
		public static Currency operator +(Currency currency, int prize)
		{
			currency.amount += prize;
			return currency;
		}

	}
}