using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GMS
{
    public class ItemManager : MonoSingleton<ItemManager>
    {
        [SerializeField] private ShopItemListSO ShopItemListSO;
        private Dictionary<int, ShopItemDataSO> haveItemDictionaey = new Dictionary<int, ShopItemDataSO>();
        private List<ShopItemDataSO> HaveAllItem = new List<ShopItemDataSO>();

        public UnityEvent<ShopItemDataSO> OnAddUpgradeItemEvent;
        public UnityEvent<ShopItemDataSO> OnAddWeaponItemEvent;


        public bool HaveItem(int key) => haveItemDictionaey.TryGetValue(key, out var item);

        public void AddItem(int key, ShopItemDataSO shopItemDataSO)
        {
            Debug.Log($"{shopItemDataSO.itemName} ±¸¸Å");
            haveItemDictionaey.Add(key, shopItemDataSO);
            if (shopItemDataSO.itemType == ItemType.Upgrade)
            {
                OnAddUpgradeItemEvent?.Invoke(shopItemDataSO);
            }
            else if (shopItemDataSO.itemType == ItemType.Weapon)
            {
                OnAddWeaponItemEvent?.Invoke(shopItemDataSO);
            }

        }

        public List<ShopItemDataSO> GetHaveAllItem()
        {
            foreach (var item in ShopItemListSO.list)
            {
                if (haveItemDictionaey.TryGetValue(item.itemKey, out ShopItemDataSO shopItem))
                    HaveAllItem.Add(shopItem);
            }

            return HaveAllItem;
        }
    }
}
