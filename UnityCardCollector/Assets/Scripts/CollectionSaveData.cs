using System;
using System.Collections.Generic;

namespace UnityCardCollector
{
    [Serializable]
    public class OwnedCardEntry
    {
        public string cardId;
        public int count;
    }

    [Serializable]
    public class CollectionSaveData
    {
        public int packTokens = 4;
        public int packsOpened;
        public List<OwnedCardEntry> cards = new List<OwnedCardEntry>();
    }
}
