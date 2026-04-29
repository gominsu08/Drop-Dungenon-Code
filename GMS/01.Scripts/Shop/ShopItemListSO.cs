using System.Collections.Generic;
using UnityEngine;

namespace GMS
{
    [CreateAssetMenu(menuName = "SO/GMS/Shop/Item/ItemList")]
    public class ShopItemListSO : ScriptableObject
    {
        public List<ShopItemDataSO> list = new List<ShopItemDataSO>();

        public List<ShopItemDataSO> weaponItemList = new List<ShopItemDataSO>();
        public List<ShopItemDataSO> upgradeItemList = new List<ShopItemDataSO>();

        private int recursionCount;

        public void OnValidate()
        {
            if (list.Count <= 0) return;

            weaponItemList.Clear();
            upgradeItemList.Clear();

            foreach (ShopItemDataSO item in list)
            {
                if (item != null)
                {
                    switch (item.itemType)
                    {
                        case ItemType.Weapon:
                            weaponItemList.Add(item); break;
                        case ItemType.Upgrade:
                            upgradeItemList.Add(item); break;
                    }
                }
                
            }

        }

        public ShopItemDataSO PickUpItem(List<ShopItemDataSO> DontPickItemList,ItemType itemType = ItemType.none)
        {
            ShopItemDataSO itemData = new ShopItemDataSO();

            switch (itemType)
            {
                case ItemType.Weapon:
                    int randomWeapon = Random.Range(0, weaponItemList.Count);
                    itemData = weaponItemList[randomWeapon];
                    break;
                case ItemType.Upgrade:
                    int randomUpgrad = Random.Range(0, upgradeItemList.Count);
                    itemData =  upgradeItemList[randomUpgrad];
                    break;
                case ItemType.none:
                    int random = Random.Range(0, list.Count);
                    itemData = list[random];
                    break;
            }

            if (DontPickItemList.Contains(itemData) && recursionCount <= 300)
            {
                recursionCount++;
                return PickUpItem(DontPickItemList, itemType);
            }
            else if (recursionCount >= 100) 
            {
                int randomUpgrad = Random.Range(0, upgradeItemList.Count);
                recursionCount = 0;
                return new ShopItemDataSO()
                {
                    itemDesc = "???",
                    itemKey = -1,
                    itemName = " SoldOut",
                    itemType = ItemType.none,
                };
            }


            return itemData;

        }

        public List<ShopItemDataSO> PickUpItemList(int count, ItemType itemType = ItemType.none)
        {
            List < ShopItemDataSO > list = new List < ShopItemDataSO >();

            for (int i = 0; i < count; i++)
            {
                switch (itemType)
                {
                    case ItemType.Weapon:
                        int randomWeapon = Random.Range(0, weaponItemList.Count);
                        list.Add( weaponItemList[randomWeapon]);
                        break;
                    case ItemType.Upgrade:
                        int randomUpgrad = Random.Range(0, upgradeItemList.Count);
                        list.Add( upgradeItemList[randomUpgrad]);
                        break;
                    case ItemType.none:
                        int random = Random.Range(0, list.Count);
                        list.Add( list[random]);
                        break;
                }
            }

            return list;
        }
    }
}
