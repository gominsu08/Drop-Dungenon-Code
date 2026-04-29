using BIS.Inputs;
using BIS.Manager;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GMS
{
    public class ShopManager : MonoSingleton<ShopManager>
    {
        [SerializeField] private RectTransform _shopMainUI, _itemCardManager, _reroleRect;
        [SerializeField] private TextMeshProUGUI _reroleText;
        [SerializeField] private ItemCard _itemCard;
        [SerializeField] private ShopItemListSO _shopItemListSO;
        [SerializeField] private PlayerInputSO _inputSO;
        [SerializeField] private GameObject _gameCanvas;
        private List<ShopItemDataSO> _showItemListSOList = new();

        private bool? isShow = null;

        private List<ItemCard> _currentCard = new List<ItemCard>();

        [Header("Item Card Transform")]
        public RectTransform itemTransform_1;
        public RectTransform itemTransform_2;
        public RectTransform itemTransform_3;

        private void Awake()
        {
            _itemCard.gameObject.SetActive(false);
        }

        public void Show()
        {
            if (isShow == true) return;
            _shopMainUI.gameObject.SetActive(true);
            _gameCanvas.SetActive(false);
            if (isShow == null)
            {
                StartCoroutine(ItemSet());
            }
            isShow = true;

        }

        public void Hide()
        {
            if (!isShow == true) return;
            _shopMainUI.gameObject.SetActive(false);
            //CISSoundManager.Instance.PlaySound("SelectSound");
            _gameCanvas.SetActive(true);
            isShow = false;
            _inputSO.SetActiveConsole(BIS.Define.EInputType.Player, true);
        }

        private void ResetItem()
        {
            for (int i = 0; i < 3; i++)
            {
                if (_currentCard[i] != null)
                {
                    Destroy(_currentCard[i].gameObject);
                }
            }
        }

        public IEnumerator ItemSet()
        {
            _currentCard.Clear();
            _showItemListSOList.Clear();

            for (int i = 0; i < 3; i++)
            {
                ItemCard card = Instantiate(_itemCard, _itemCardManager.transform);
                card.gameObject.SetActive(true);
                _currentCard.Add(card);

                if (ItemManager.Instance.GetHaveAllItem() != null)
                {
                    var list = ItemManager.Instance.GetHaveAllItem();

                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            if (item != null)
                                _showItemListSOList.Add(item);
                        }
                    }
                }


                ShopItemDataSO itemData = _shopItemListSO.PickUpItem(_showItemListSOList);
                _showItemListSOList.Add(itemData);

                card.Initialize(itemData);

                switch (i)
                {
                    case 0:
                        CardMove(itemTransform_1, card);
                        break;
                    case 1:
                        CardMove(itemTransform_2, card);
                        break;
                    case 2:
                        CardMove(itemTransform_3, card);
                        break;
                }


                yield return new WaitForSeconds(0.25f);
            }
        }

        public void CardMove(RectTransform rect, ItemCard card)
        {
            card.isCanBuy = false;
            RectTransform myRect = card.GetComponent<RectTransform>();

            myRect.anchoredPosition = new Vector3(2000, rect.anchoredPosition.y, 0);

            myRect.DOAnchorPos(rect.anchoredPosition, 0.35f).OnComplete(() =>
            {
                card.TurnCard();
            });
        }
        private bool _isCanShake = true;
        public void ReRole()
        {
            //CISSoundManager.Instance.PlaySound("SelectSound");
            if (Managers.GameScene.Coin - 40 < 0)
            {
                if (_isCanShake == true)
                {

                    _reroleText.DOColor(Color.red, 0.35f).OnComplete(() =>
                    {
                        _reroleText.DOColor(Color.white, 0.35f);
                    });
                }
                return;
            }
            Managers.GameScene.RemoveCoint(40);

            ResetItem();
            StartCoroutine(ItemSet());
        }
    }
}
