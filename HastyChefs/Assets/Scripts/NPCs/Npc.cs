using HastyChefs.Player;
using HastyChefs.Player.Interaction;
using NPCs;
using PurrNet;
using UnityEngine;

[System.Serializable]
public class ShopItem
{
    public string itemName;
    public int price;
}

public class Npc : NetworkBehaviour, IInteractable
{
    public string npcName = "Shopkeeper";
    [TextArea] public string greeting = "Welcome to my shop!.";
    public ShopItem[] stock;

    public string Prompt => $"Talk to {npcName}";

    public bool CanInteract(PlayerInteractor who) => true;

    // Server only
    public void ServerInteract(PlayerInteractor who)
    {
        Debug.Log($"3. server: ServerInteract, owner = {who.owner}");
        if (who.owner.HasValue)
            OpenShopTarget(who.owner.Value, who);
    }

    // Runs only on the client of the player who interacted
    [TargetRpc]
    private void OpenShopTarget(PlayerID target, PlayerInteractor who)
    {
        Debug.Log("4. client: OpenShopTarget");
        var player = who.GetComponent<PlayerController_P_Oceans>();
        ShopUI.Instance.Open(this, player);
    }
}