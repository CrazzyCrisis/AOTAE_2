using UnityEngine;

[CreateAssetMenu(fileName = "PlayerItem", menuName = "Scriptable Objects/PlayerItem")]
public class PlayerItem : ScriptableObject
{
    public Sprite itemSprite;
    public GameObject itemPrefab;
    public string itemName;

    public virtual void UseItem()
    {
        // Implement the logic for using the item here
        Debug.Log($"Using item: {itemName}");
    }

    public virtual void UpdateUI()
    {
        // Implement the logic for updating the UI here
        Debug.Log($"Updating UI for item: {itemName}");
    }
}
