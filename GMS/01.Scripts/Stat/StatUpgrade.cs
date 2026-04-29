using BIS.Players;
using UnityEngine;

namespace GMS
{
    public class StatUpgrade : MonoBehaviour
    {
        [SerializeField] private Player player;

        private void Awake()
        {

        }

        public void StatUp(ShopItemDataSO itemDataSO)
        {
            player.EntityStat.AddStatPoint(itemDataSO.statPiece.Piece.statType, itemDataSO.statPiece.Piece.amount);
        }
    }
}
