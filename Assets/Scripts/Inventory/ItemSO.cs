using UnityEngine;
[CreateAssetMenu(fileName = "Item", menuName ="NewItem")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int maxStackSize;
    // for later ground object & picking up (christian?)
    public GameObject itemPrefab;
    //item that you hold  in hand
    public GameObject handItemPrefab;
}
