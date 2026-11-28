using UnityEngine;

[System.Serializable]
public class ShopItem
{
    public string itemName;
    public int price;
}

public class Npc : MonoBehaviour
{
    public string npcName = "Shopkeeper";
    [TextArea] public string greeting = "Welcome to my shop!.";
    public ShopItem[] stock;

    public void Interact(PlayerController player)
    {
        ShopUI.Instance.Open(this, player);
    }
}