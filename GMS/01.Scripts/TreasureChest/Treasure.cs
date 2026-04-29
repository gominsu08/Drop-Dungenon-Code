using System;

namespace GMS
{
    public class Treasure : ItemCard
    {
        public Action OnSelectEvent;

        public override void Buy()
        {
            if (!isCanBuy) return;
            ItemManager.Instance.AddItem(_shopItemData.itemKey, _shopItemData);
            OnSelectEvent?.Invoke();

            //삭제처리 제대로 만들기
            Destroy(gameObject);
        }

    }
}
