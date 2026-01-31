using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "KeeperData",menuName = "ScriptableObjects/Keeper/Data")]
public class KeeperData : ScriptableObject
{
    public List<ItemSO> PermanentInventory = new List<ItemSO>();
    public List<WeightedItem> Inventory = new List<WeightedItem>();
    public Vector2Int minMaxItems = new Vector2Int(1, 1);
    public bool discount;
    public int classItems;
    public List<KeeperDialogue> worldDialogues = new List<KeeperDialogue>();
    public List<KeeperDialogue> greetingDialogues = new List<KeeperDialogue>();
    public List<KeeperDialogue> departureDialogues = new List<KeeperDialogue>();
    public bool importantText;
}

