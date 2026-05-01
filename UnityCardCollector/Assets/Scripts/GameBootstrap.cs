using UnityEngine;

namespace UnityCardCollector
{
    public class GameBootstrap : MonoBehaviour
    {
        private CardDatabase _cardDatabase;
        private CollectionManager _collectionManager;
        private PackOpeningSystem _packSystem;
        private CardBattleManager _battleManager;

        private string _lastStatusMessage = "Welcome! Open a pack to begin.";

        private void Awake()
        {
            Application.targetFrameRate = 60;

            _cardDatabase = CardDatabase.BuildDefaultSet();
            _collectionManager = new CollectionManager(_cardDatabase);
            _packSystem = new PackOpeningSystem(_collectionManager, _cardDatabase);
            _battleManager = new CardBattleManager(_collectionManager, _cardDatabase);
        }

        private void OnGUI()
        {
            const int panelWidth = 560;
            const int lineHeight = 28;
            const int margin = 20;

            GUILayout.BeginArea(new Rect(margin, margin, panelWidth, Screen.height - margin * 2), GUI.skin.box);
            GUILayout.Label("2D Card Collector Prototype");
            GUILayout.Space(8);
            GUILayout.Label($"Cards collected: {_collectionManager.GetOwnedDistinctCount()} / {_collectionManager.GetTotalCards()}");
            GUILayout.Label($"Pack tokens: {_collectionManager.PackTokens}");
            GUILayout.Space(8);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Open Pack (cost 1 token)", GUILayout.Height(lineHeight)))
            {
                OpenPackAndSummarize();
            }

            if (GUILayout.Button("Grant +1 Token", GUILayout.Height(lineHeight)))
            {
                _collectionManager.AddPackTokens(1);
                _lastStatusMessage = "Granted 1 pack token.";
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8);

            if (GUILayout.Button("Play Quick Battle", GUILayout.Height(lineHeight)))
            {
                _lastStatusMessage = _battleManager.PlayQuickBattle();
            }

            GUILayout.Space(12);
            GUILayout.Label("Collection:");
            foreach (var row in _collectionManager.BuildCollectionSummaryRows())
            {
                GUILayout.Label(row);
            }

            GUILayout.FlexibleSpace();
            GUILayout.Space(8);
            GUILayout.Label("Status:");
            GUILayout.TextArea(_lastStatusMessage, GUILayout.MinHeight(60));
            GUILayout.EndArea();
        }

        private void OpenPackAndSummarize()
        {
            if (!_packSystem.TryOpenPack(5, out var openedCards, out var failureReason))
            {
                _lastStatusMessage = failureReason;
                return;
            }

            var text = "Opened pack:\n";
            foreach (var card in openedCards)
            {
                text += $"- {card.Name} [{card.Rarity}] (ATK {card.Attack} / HP {card.Health})\n";
            }

            if (_collectionManager.HasCompleteSet())
            {
                text += "Complete set achieved! +3 bonus tokens granted.";
                _collectionManager.AddPackTokens(3);
            }

            _lastStatusMessage = text;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateBootstrapIfMissing()
        {
            if (FindObjectOfType<GameBootstrap>() != null)
            {
                return;
            }

            var gameObject = new GameObject("GameBootstrap");
            gameObject.AddComponent<GameBootstrap>();
        }
    }
}
