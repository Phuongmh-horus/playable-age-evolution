using System;

namespace GamePlay.Crushers
{
	[Serializable]
	public struct CardSpawnRequestData
	{
		public int Id;

		public int Level;

		public int Amount;

		public CardType CardType;

		public CardSpawnRequestData(int level, int amount)
		{
			Id = level;
			Level = level;
			Amount = amount;
			CardType = CardType.Character;
		}

		public CardSpawnRequestData(int level, int amount, CardType cardType)
		{
			Id = level;
			Level = level;
			Amount = amount;
			CardType = cardType;
		}

		public CardSpawnRequestData(int id, int level, int amount, CardType cardType)
		{
			Id = id;
			Level = level;
			Amount = amount;
			CardType = cardType;
		}
	}
}
