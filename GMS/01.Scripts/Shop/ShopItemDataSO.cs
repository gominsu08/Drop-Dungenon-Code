using UnityEngine;




namespace GMS
{

    public enum ItemType
    {
        Upgrade,
        Weapon,
        none
    }


    [CreateAssetMenu(menuName = "SO/GMS/Shop/Item/ItemData")]
    public class ShopItemDataSO : ScriptableObject
    {
        public ItemType itemType;
        public int itemKey;
        public int buyCount;
        public string itemDesc;
        public string itemName;
        public StatPieceSO statPiece;
        public Sprite itemSprite;
    }
}


