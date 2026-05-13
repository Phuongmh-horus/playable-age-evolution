using System;

namespace GamePlay.Crushers
{
	[Serializable]
	internal struct NormalizedCardSpawnRequest
	{
		public int Id;

		public int Level;

		public int Amount;

		public CardType CardType;

		public bool IsCharacter => CardType == CardType.Character || CardType == CardType.Character;
	}
}
