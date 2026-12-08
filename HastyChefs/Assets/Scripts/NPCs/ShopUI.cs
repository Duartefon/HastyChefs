using HastyChefs.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NPCs
{
    public class ShopUI : MonoBehaviour
    {
        public static ShopUI Instance;

        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text greetingText;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Transform itemContainer;
        [SerializeField] private Button itemButtonPrefab;
        [SerializeField] private Button closeButton;

        private Npc npc;
        private PlayerController_P_Oceans player;
        private bool open;

        private void Awake()
        {
            Instance = this;
        }

        public void Open(Npc n, PlayerController_P_Oceans p)
        {
            npc = n;
            player = p;
            open = true;

            nameText.text = npc.npcName;
            greetingText.text = npc.greeting;
            messageText.text = "";
            goldText.text = $"Gold: {player.gold}";

            foreach (Transform child in itemContainer)
                Destroy(child.gameObject);

            foreach (var item in npc.stock)
            {
                var captured = item;
                var btn = Instantiate(itemButtonPrefab, itemContainer);
                btn.GetComponentInChildren<TMP_Text>().text = $"{item.itemName} - {item.price}g";
                btn.onClick.AddListener(() => Buy(captured));
            }

            panel.SetActive(true);
            player.SetFrozen(true);
        }

        private void Buy(ShopItem item)
        {
            if (player.gold >= item.price)
            {
                player.gold -= item.price;
                player.inventory.Add(item.itemName);
                messageText.text = $"Bought {item.itemName}!";
                goldText.text = $"Gold: {player.gold}";
            }
            else
                messageText.text = "Not enough gold.";
        }

        public void Close()
        {
            if (!open) return;
            open = false;
            panel.SetActive(false);
            player.SetFrozen(false);
        }
    }
}