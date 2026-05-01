using System.Collections.Generic;
using UnityEngine;

namespace UnityCardCollector
{
    public class CardDatabase
    {
        private readonly List<CardData> _cards;

        public CardDatabase(List<CardData> cards)
        {
            _cards = cards ?? new List<CardData>();
        }

        public IReadOnlyList<CardData> Cards => _cards;

        public static CardDatabase BuildDefaultSet()
        {
            return new CardDatabase(new List<CardData>
            {
                new CardData("sprout_fox", "Sprout Fox", CardRarity.Common, 2, 3, 1, "A quick forest scavenger."),
                new CardData("stone_turtle", "Stone Turtle", CardRarity.Common, 1, 6, 1, "A patient wall with a rocky shell."),
                new CardData("ember_imp", "Ember Imp", CardRarity.Common, 3, 2, 1, "Loves setting leaves on fire."),
                new CardData("mist_owl", "Mist Owl", CardRarity.Common, 2, 2, 2, "Strikes from the fog."),
                new CardData("brook_knight", "Brook Knight", CardRarity.Uncommon, 3, 5, 2, "A disciplined duelist from river towns."),
                new CardData("thunder_mole", "Thunder Mole", CardRarity.Uncommon, 5, 3, 2, "Digs tunnels and lightning rods."),
                new CardData("moon_huntress", "Moon Huntress", CardRarity.Uncommon, 4, 4, 3, "Tracks prey by moonlight."),
                new CardData("iron_giantling", "Iron Giantling", CardRarity.Rare, 6, 7, 4, "Built from ancient war scrap."),
                new CardData("storm_dancer", "Storm Dancer", CardRarity.Rare, 7, 4, 4, "Moves like rolling thunder."),
                new CardData("void_oracle", "Void Oracle", CardRarity.Epic, 8, 6, 5, "Reads futures hidden between stars."),
                new CardData("dawn_phoenix", "Dawn Phoenix", CardRarity.Legendary, 10, 8, 6, "Reborn from every sunrise.")
            });
        }

        public CardData GetById(string id)
        {
            return _cards.Find(card => card.Id == id);
        }

        public CardData GetRandomCardByRarity(CardRarity rarity)
        {
            var pool = _cards.FindAll(card => card.Rarity == rarity);
            if (pool.Count == 0)
            {
                return null;
            }

            return pool[Random.Range(0, pool.Count)];
        }

        public CardData GetRandomCard()
        {
            if (_cards.Count == 0)
            {
                return null;
            }

            return _cards[Random.Range(0, _cards.Count)];
        }
    }
}
