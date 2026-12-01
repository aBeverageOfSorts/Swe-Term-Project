using System;
using UnityEngine;

//fixed slot inventory, 1 = pistol, 2 = hammer, 3 = keycard, 4 = spare
//picking something up keeps it forever and equips it, 1-4 equips, space uses it
public class PlayerInventory : MonoBehaviour
{
    public const int SlotCount = 4;
    public static readonly string[] SlotNames = { "Pistol", "Hammer", "Keycard", "Spare" };

    //placeholder colors until we have art
    public static readonly Color[] SlotColors =
    {
        new Color(0.25f, 0.25f, 0.25f),
        new Color(0.55f, 0.35f, 0.15f),
        new Color(0.20f, 0.50f, 1.00f),
        new Color(0.60f, 0.60f, 0.60f),
    };

    readonly bool[] owned = new bool[SlotCount];
    readonly IUsableItem[] items = new IUsableItem[SlotCount];
    int equipped = -1;

    //the hotbar listens to this to redraw
    public event Action Changed;

    public int Equipped => equipped;
    public bool Has(int slot) => slot >= 0 && slot < SlotCount && owned[slot];

    void Start()
    {
        //make the hotbar if the scene doesnt have one
        if (FindAnyObjectByType<HotbarUI>() == null)
            new GameObject("[Hotbar]").AddComponent<HotbarUI>().Bind(this);
    }

    void Update()
    {
        //no input while paused or after the game ends
        if (Time.timeScale == 0f) return;

        for (int i = 0; i < SlotCount; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Equip(i);

        if (Input.GetKeyDown(KeyCode.Space)) UseEquipped();
    }

    //called by ItemPickup when you walk into an item
    public void Give(int slot)
    {
        if (slot < 0 || slot >= SlotCount) return;
        owned[slot] = true;
        Debug.Log("[Inventory] picked up " + SlotNames[slot]);
        Equip(slot);
    }

    public void Equip(int slot)
    {
        if (!Has(slot)) return;
        equipped = slot;
        Changed?.Invoke();
    }

    //item scripts (like the pistol) register here so space knows what to run
    public void Register(int slot, IUsableItem item)
    {
        if (slot >= 0 && slot < SlotCount) items[slot] = item;
    }

    void UseEquipped()
    {
        if (equipped < 0) return;
        if (items[equipped] != null) items[equipped].Use();
        else Debug.Log("[Inventory] " + SlotNames[equipped] + " doesnt do anything yet");
    }
}

//anything you can use with space
public interface IUsableItem
{
    void Use();
}
