using System.Collections.Generic;
using UnityEngine;

namespace UnityCardCollector
{
    public class PackOpeningSystem
    {
        private readonly CollectionManager _collectionManager;
        private readonly CardDatabase _database;

        public PackOpeningSystem(CollectionManager collectionManager, CardDatabase database)
        {
            _collectionManager = collectionManager;
            _database = database;
        }

        public bool TryOpenPack(int cardsPerPack, out List<CardData> openedCards, out string error)
        {
            openedCards = new List<CardData>();
            error = string.Empty;

            if (cardsPerPack <= 0)
            {
                error = "Invalid pack size.";
                return false;
            }

            if (!_collectionManager.ConsumePackToken())
            {
                error = "No pack tokens left. Press Grant +1 Token.";
                return false;
            }

            for (int i = 0; i < cardsPerPack; i++)
            {
                CardRarity rarity = RollRarity();
                CardData card = _database.GetRandomCardByRarity(rarity) ?? _database.GetRandomCard();
                if (card == null)
                {
                    continue;
                }

                _collectionManager.AddCardToCollection(card);
                openedCards.Add(card);
            }

            return true;
        }

        private static CardRarity RollRarity()
        {
            float roll = Random.value;
            if (roll < 0.60f)
            {
                return CardRarity.Common;
            }

            if (roll < 0.83f)
            {
                return CardRarity.Uncommon;
            }

            if (roll < 0.95f)
            {
                return CardRarity.Rare;
            }

            if (roll < 0.995f)
            {
                return CardRarity.Epic;
            }

            return CardRarity.Legendary;
        }
    }
}
