using System;
using UnityEngine;

namespace GMS
{
    public class PlayerDataManager : MonoSingleton<PlayerDataManager>
    {
        public event Action<int> CoinValueChangeEvent;
        private int coin;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
        private void Start()
        {
            CoinValueChangeEvent?.Invoke(coin);
        }
        public int Coin
        {
            get { return coin; }
        }

        public void AddCoin(int count)
        {
            coin += count;
            CoinValueChangeEvent?.Invoke(coin);
        }

        public bool RemoveCoin(int count)
        {
            if (Coin - count >= 0)
            {
                coin -= count;
                CoinValueChangeEvent?.Invoke(coin);
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                AddCoin(1000);
            }
        }
    }
}
