using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UnityCardCollector
{
    public class CardBattleManager
    {
        private readonly CollectionManager _collectionManager;
        private readonly CardDatabase _database;
        private readonly List<CardData> _playerDeck = new List<CardData>();
        private readonly List<CardData> _enemyDeck = new List<CardData>();

        public CardBattleManager(CollectionManager collectionManager, CardDatabase database)
        {
            _collectionManager = collectionManager;
            _database = database;
        }

        public string PlayQuickBattle()
        {
            _playerDeck.Clear();
            _enemyDeck.Clear();

            List<CardData> ownedCards = _collectionManager.GetCollectedCards();
            if (ownedCards.Count == 0)
            {
                return "You have no cards yet. Open packs first.";
            }

            _playerDeck.AddRange(ownedCards
                .OrderByDescending(card => card.GetPowerRating())
                .Take(5));

            _enemyDeck.AddRange(_database.Cards
                .OrderBy(_ => Random.value)
                .Take(5));

            int playerHp = 24;
            int enemyHp = 24;
            string log = "Quick battle started!\n";

            for (int i = 0; i < Mathf.Min(_playerDeck.Count, _enemyDeck.Count); i++)
            {
                CardData playerCard = _playerDeck[i];
                CardData enemyCard = _enemyDeck[i];

                int playerDamage = Mathf.Max(1, playerCard.Attack - enemyCard.Health / 4);
                int enemyDamage = Mathf.Max(1, enemyCard.Attack - playerCard.Health / 4);

                enemyHp -= playerDamage;
                playerHp -= enemyDamage;

                log += $"Round {i + 1}: {playerCard.Name} dealt {playerDamage}, {enemyCard.Name} dealt {enemyDamage}. " +
                       $"HP You {playerHp} / Enemy {enemyHp}\n";

                if (playerHp <= 0 || enemyHp <= 0)
                {
                    break;
                }
            }

            if (playerHp == enemyHp)
            {
                log += "Draw! Rewards: +1 pack token.";
                _collectionManager.AddPackTokens(1);
                return log;
            }

            bool playerWon = playerHp > enemyHp;
            if (playerWon)
            {
                log += "Victory! Rewards: +2 pack tokens.";
                _collectionManager.AddPackTokens(2);
            }
            else
            {
                log += "Defeat. Consolation reward: +1 pack token.";
                _collectionManager.AddPackTokens(1);
            }

            return log;
        }
    }
}
