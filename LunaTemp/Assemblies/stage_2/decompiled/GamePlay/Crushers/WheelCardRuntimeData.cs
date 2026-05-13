using System;

namespace GamePlay.Crushers
{
	[Serializable]
	internal struct WheelCardRuntimeData
	{
		public int Id;

		public int Level;

		public CardType CardType;

		public bool IsCharacter => CardType == CardType.Character || CardType == CardType.Character;

		public WheelCardRuntimeData(int id, int level, CardType cardType)
		{
			Id = id;
			Level = level;
			CardType = cardType;
		}
	}
}
