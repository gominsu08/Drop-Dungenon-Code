using BIS.Manager;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GMS
{
    public class ItemCard : MonoBehaviour
    {
        [SerializeField] protected RectTransform _myRect;
        [SerializeField] protected TextMeshProUGUI _itemName, _itemDesc, _itemBuyCoin;
        [SerializeField] protected Image _sprite;
        protected ShopItemDataSO _shopItemData;

        public bool isCanBuy = true;

        public virtual void Initialize(ShopItemDataSO shopItemData)
        {
            _shopItemData = shopItemData;
            _itemName.SetText(_shopItemData.itemName);
            _itemDesc.SetText(_shopItemData.itemDesc);
            _itemBuyCoin.SetText(shopItemData.buyCount.ToString());
            if (shopItemData.itemType != ItemType.none)
            {
                _sprite.sprite = _shopItemData.itemSprite;
            }


        }

        private bool _isCanShake = true;

        public virtual void Buy()
        {
            if (!isCanBuy) return;
            //CISSoundManager.Instance.PlaySound("SelectSound");
            if (Managers.GameScene.Coin - _shopItemData.buyCount < 0) 
            {
                if (_isCanShake == true)
                {
                    _isCanShake = false;
                    transform.DOShakePosition(0.5f, 40).OnComplete(() =>
                    {
                        _isCanShake = true;
                    });

                    //transform.DOShakeRotation(0.5f, 20).OnComplete(() =>
                    //{
                    //    _isCanShake = true;
                    //});

                    _itemBuyCoin.DOColor(Color.red, 0.35f).OnComplete(() =>
                    {
                        _itemBuyCoin.DOColor(Color.white, 0.35f);
                    });
                }
                return;
            }


            Managers.GameScene.RemoveCoint(_shopItemData.buyCount);

           

            ItemManager.Instance.AddItem(_shopItemData.itemKey, _shopItemData);

            //삭제처리 제대로 만들기
            Destroy(gameObject);
        }

        public virtual void TurnCard()
        {
            _myRect.DORotate(new Vector3(0, 0, 0), 0.4f).OnComplete(() =>
            {
                if (_shopItemData.itemType == ItemType.none) return;
                isCanBuy = true;
            });
        }
    }
}
