using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityCardCollector
{
    public class CollectionManager
    {
        private const string SaveKey = "card_collection_v1";

        private readonly CardDatabase _database;
        private CollectionSaveData _saveData;
        private readonly Dictionary<string, int> _ownedCounts = new Dictionary<string, int>();

        public CollectionManager(CardDatabase database)
        {
            _database = database;
            Load();
        }

        public int PackTokens => _saveData.packTokens;

        public int GetOwnedDistinctCount()
        {
            return _ownedCounts.Count(pair => pair.Value > 0);
        }

        public int GetTotalCards()
        {
            return _database.Cards.Count;
        }

        public int GetOwnedCount(string cardId)
        {
            return _ownedCounts.TryGetValue(cardId, out int count) ? count : 0;
        }

        public void AddPackTokens(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _saveData.packTokens += amount;
            Save();
        }

        public bool ConsumePackToken()
        {
            if (_saveData.packTokens <= 0)
            {
                return false;
            }

            _saveData.packTokens--;
            _saveData.packsOpened++;
            Save();
            return true;
        }

        public void AddCardToCollection(CardData card)
        {
            if (card == null || string.IsNullOrWhiteSpace(card.Id))
            {
                return;
            }

            _ownedCounts.TryGetValue(card.Id, out int count);
            _ownedCounts[card.Id] = count + 1;
            Save();
        }

        public List<CardData> GetCollectedCards()
        {
            var collected = new List<CardData>();
            foreach (var ownedPair in _ownedCounts)
            {
                if (ownedPair.Value <= 0)
                {
                    continue;
                }

                var card = _database.GetById(ownedPair.Key);
                if (card != null)
                {
                    collected.Add(card);
                }
            }

            return collected;
        }

        public bool HasCompleteSet()
        {
            if (_database.Cards.Count == 0)
            {
                return false;
            }

            foreach (var card in _database.Cards)
            {
                if (GetOwnedCount(card.Id) <= 0)
                {
                    return false;
                }
            }

            return true;
        }

        public IEnumerable<string> BuildCollectionSummaryRows()
        {
            foreach (var card in _database.Cards.OrderBy(c => c.Rarity).ThenBy(c => c.Name))
            {
                int count = GetOwnedCount(card.Id);
                string marker = count > 0 ? "Owned" : "Missing";
                yield return $"{card.Name} [{card.Rarity}] x{count} ({marker})";
            }
        }

        private void Load()
        {
            _ownedCounts.Clear();
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                _saveData = new CollectionSaveData();
                return;
            }

            _saveData = JsonUtility.FromJson<CollectionSaveData>(json) ?? new CollectionSaveData();
            if (_saveData.cards == null)
            {
                _saveData.cards = new List<OwnedCardEntry>();
            }

            foreach (var entry in _saveData.cards)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.cardId) || entry.count <= 0)
                {
                    continue;
                }

                _ownedCounts[entry.cardId] = entry.count;
            }
        }

        private void Save()
        {
            _saveData.cards = _ownedCounts
                .OrderBy(pair => pair.Key)
                .Select(pair => new OwnedCardEntry { cardId = pair.Key, count = pair.Value })
                .ToList();

            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_saveData));
            PlayerPrefs.Save();
        }
    }
}
