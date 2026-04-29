using BIS.Inputs;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GMS
{
    public class TreasureManager : MonoSingleton<TreasureManager>
    {
        [SerializeField] private RectTransform _tresureChestUI;
        [SerializeField] private RectTransform _tresureChestItemUI;
        [SerializeField] private Treasure _treasure;
        [SerializeField] private ShopItemListSO _shopItemListSO;
        [SerializeField] private PlayerInputSO _inputSO;
        [SerializeField] private GameObject _gameCanvus;

        private List<ShopItemDataSO> _showItemListSOList = new();

        private List<Treasure> _currentCard = new List<Treasure>();

        [Header("Item Card Transform")]
        public RectTransform itemTransform_1;
        public RectTransform itemTransform_2;
        public RectTransform itemTransform_3;
        internal void Show()
        {
            _tresureChestUI.gameObject.SetActive(true);
            _inputSO.SetActiveConsole(BIS.Define.EInputType.Player, false);
            _gameCanvus.SetActive(false);
            StartCoroutine(ItemSet());
        }

        public void Hide()
        {
            _tresureChestUI.gameObject.SetActive(false);
            _gameCanvus.SetActive(true);
            //CISSoundManager.Instance.PlaySound("SelectSound");
            _inputSO.SetActiveConsole(BIS.Define.EInputType.Player, true);
            ItemReset();
        }

        public void ItemReset()
        {
            for (int i = 0; i < 3; i++)
            {
                if (_currentCard.Count > 0)
                {
                    if (_currentCard[i] != null)
                    {
                        Destroy(_currentCard[i].gameObject);
                    }
                }
            }

            _currentCard.Clear();
        }


        private void Awake()
        {
            _treasure.gameObject.SetActive(false);
        }
        public IEnumerator ItemSet()
        {
            _showItemListSOList.Clear();
            for (int i = 0; i < 3; i++)
            {
                Treasure card = Instantiate(_treasure, _tresureChestItemUI.transform);
                card.OnSelectEvent += () =>
                {
                    Hide();
                };
                card.gameObject.SetActive(true);
                _currentCard.Add(card);

                foreach (var item in ItemManager.Instance.GetHaveAllItem())
                {
                    _showItemListSOList.Add(item);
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

        public void CardMove(RectTransform rect, Treasure card)
        {
            card.isCanBuy = false;
            RectTransform myRect = card.GetComponent<RectTransform>();

            myRect.anchoredPosition = new Vector3(0, -1300, 0);

            myRect.DOAnchorPos(rect.anchoredPosition, 0.35f).OnComplete(() =>
            {
                card.TurnCard();
            });
        }
    }
}
