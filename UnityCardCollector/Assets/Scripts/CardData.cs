using System;

namespace UnityCardCollector
{
    public enum CardRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    [Serializable]
    public class CardData
    {
        public string Id;
        public string Name;
        public CardRarity Rarity;
        public int Attack;
        public int Health;
        public int EnergyCost;
        public string Description;

        public CardData(
            string id,
            string name,
            CardRarity rarity,
            int attack,
            int health,
            int energyCost,
            string description)
        {
            Id = id;
            Name = name;
            Rarity = rarity;
            Attack = attack;
            Health = health;
            EnergyCost = energyCost;
            Description = description;
        }

        public int GetPowerRating()
        {
            return Attack * 2 + Health - EnergyCost;
        }
    }
}
